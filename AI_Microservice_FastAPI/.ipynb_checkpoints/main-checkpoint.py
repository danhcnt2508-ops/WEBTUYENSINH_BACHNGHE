# -*- coding: utf-8 -*-
"""
FastAPI Microservice - Dịch vụ Phân loại Ý định Phản hồi Tuyển sinh (Mức 1)
Trường Cao đẳng Bách Nghệ TP.HCM
Cung cấp các endpoint:
- GET  /health  : Kiểm tra tình trạng hoạt động và phiên bản mô hình
- POST /predict : Phân loại câu hỏi thí sinh vào 5 nhãn NhanPhanLoaiNLP
"""

import os
from contextlib import asynccontextmanager
from pathlib import Path
from typing import Any, Dict

import joblib
import numpy as np
from fastapi import FastAPI, HTTPException
from fastapi.middleware.cors import CORSMiddleware
from pydantic import BaseModel, Field

from text_preprocessor import preprocess_for_inference

# Cấu hình đường dẫn & tham số mô hình
BASE_DIR = Path(__file__).resolve().parent
ARTIFACTS_DIR = BASE_DIR / "artifacts"
VECTORIZER_PATH = Path(os.getenv("VECTORIZER_PATH", ARTIFACTS_DIR / "vectorizer.joblib"))
MODEL_PATH = Path(os.getenv("MODEL_PATH", ARTIFACTS_DIR / "model_baseline.joblib"))

MODEL_VERSION = os.getenv("MODEL_VERSION", "baseline-v1")
CONFIDENCE_THRESHOLD = float(os.getenv("CONFIDENCE_THRESHOLD", "0.60"))

# Bộ nhớ đệm toàn cục lưu vectorizer và model sau khi nạp
ml_artifacts: Dict[str, Any] = {
    "vectorizer": None,
    "model": None,
    "classes": [],
}


def _softmax(scores: np.ndarray) -> np.ndarray:
    """Chuyển đổi decision_function (nếu dùng LinearSVC thuần) sang phân phối xác suất [0, 1]."""
    shifted = scores - np.max(scores)
    exp_scores = np.exp(shifted)
    return exp_scores / np.sum(exp_scores)


@asynccontextmanager
async def lifespan(app: FastAPI):
    """Nạp artifacts mô hình ML một lần duy nhất khi FastAPI khởi động."""
    if not VECTORIZER_PATH.exists():
        raise FileNotFoundError(f"Không tìm thấy tệp vectorizer tại: {VECTORIZER_PATH}")
    if not MODEL_PATH.exists():
        raise FileNotFoundError(f"Không tìm thấy tệp model tại: {MODEL_PATH}")

    vectorizer = joblib.load(VECTORIZER_PATH)
    model = joblib.load(MODEL_PATH)

    ml_artifacts["vectorizer"] = vectorizer
    ml_artifacts["model"] = model
    ml_artifacts["classes"] = [str(c) for c in getattr(model, "classes_", [])]

    print(f"[STARTUP] Đã nạp thành công mô hình '{MODEL_VERSION}' với các nhãn: {ml_artifacts['classes']}")
    yield
    ml_artifacts.clear()


app = FastAPI(
    title="BachNghe Admissions NLP Microservice",
    description="Dịch vụ RESTful API phân loại ý định câu hỏi tuyển sinh (Mức 1 - Baseline ML)",
    version=MODEL_VERSION,
    lifespan=lifespan,
)

# Cho phép gọi chéo nguồn (CORS) từ cổng localhost của ASP.NET MVC 5 trên Visual Studio
app.add_middleware(
    CORSMiddleware,
    allow_origins=["*"],
    allow_credentials=True,
    allow_methods=["*"],
    allow_headers=["*"],
)


class PredictRequest(BaseModel):
    """Schema dữ liệu đầu vào cho endpoint POST /predict."""
    text: str = Field(
        ...,
        min_length=1,
        max_length=2000,
        description="Nội dung câu hỏi hoặc phản hồi của thí sinh cần phân loại",
        examples=["Em mới tốt nghiệp THCS học Trung cấp 9+ ngành Công nghệ ô tô có được miễn học phí không ạ?"],
    )


class PredictResponse(BaseModel):
    """Schema dữ liệu đầu ra chuẩn hóa khớp với bảng TinNhanChiTiet trong SQL Server."""
    ma_nhan_nlp: str = Field(..., description="Mã nhãn khớp cột MaNhan trong bảng NhanPhanLoaiNLP")
    do_tin_cai: float = Field(..., ge=0.0, le=1.0, description="Xác suất tin cậy của dự đoán (0.0 - 1.0)")
    can_chuyen_can_bo: bool = Field(..., description="True nếu do_tin_cai < 0.60 để kích hoạt Fallback")
    model_version: str = Field(..., description="Phiên bản mô hình đang phục vụ")


@app.get("/health", tags=["System"])
def health_check():
    """Kiểm tra trạng thái sống của Microservice và thông tin mô hình đã nạp."""
    is_ready = ml_artifacts["vectorizer"] is not None and ml_artifacts["model"] is not None
    if not is_ready:
        raise HTTPException(status_code=503, detail="Mô hình ML chưa sẵn sàng.")

    return {
        "status": "healthy",
        "service": "BachNghe Admissions NLP Microservice",
        "model_version": MODEL_VERSION,
        "confidence_threshold": CONFIDENCE_THRESHOLD,
        "supported_labels": ml_artifacts["classes"],
    }


@app.post("/predict", response_model=PredictResponse, tags=["NLP Inference"])
def predict_intent(payload: PredictRequest):
    """
    Tiền xử lý chuỗi đầu vào (Unicode NFC + Ẩn danh 5 thẻ PII) và dự đoán nhãn ý định NLP.
    """
    vectorizer = ml_artifacts.get("vectorizer")
    model = ml_artifacts.get("model")

    if vectorizer is None or model is None:
        raise HTTPException(status_code=503, detail="Hệ thống AI chưa nạp được mô hình.")

    cleaned_text = preprocess_for_inference(payload.text)
    if not cleaned_text:
        raise HTTPException(status_code=400, detail="Nội dung văn bản không hợp lệ sau khi chuẩn hóa.")

    # Trích xuất đặc trưng TF-IDF
    features = vectorizer.transform([cleaned_text])

    # Tính xác suất dự đoán trên từng nhãn
    if hasattr(model, "predict_proba"):
        probs = model.predict_proba(features)[0]
    elif hasattr(model, "decision_function"):
        raw_scores = model.decision_function(features)[0]
        probs = _softmax(np.asarray(raw_scores, dtype=float))
    else:
        pred_label = str(model.predict(features)[0])
        return PredictResponse(
            ma_nhan_nlp=pred_label,
            do_tin_cai=1.0,
            can_chuyen_can_bo=False,
            model_version=MODEL_VERSION,
        )

    best_idx = int(np.argmax(probs))
    predicted_label = str(model.classes_[best_idx])
    confidence_score = round(float(probs[best_idx]), 4)
    need_human_handoff = bool(confidence_score < CONFIDENCE_THRESHOLD)

    return PredictResponse(
        ma_nhan_nlp=predicted_label,
        do_tin_cai=confidence_score,
        can_chuyen_can_bo=need_human_handoff,
        model_version=MODEL_VERSION,
    )