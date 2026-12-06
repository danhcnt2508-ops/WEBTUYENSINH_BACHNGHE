# WEBTUYENSINH_BACHNGHE
Lưu trữ mã nguồn đề tài WEBTUYENSINH_BACHNGHE - môn học Thực tập ngành
# HỆ THỐNG SỐ HÓA QUY TRÌNH TIẾP NHẬN HỒ SƠ TUYỂN SINH, TRỢ LÝ TƯ VẤN VÀ PHÂN LOẠI PHẢN HỒI THÍ SINH (MỨC 1 - THỰC TẬP NGÀNH)

**Đơn vị áp dụng:** Trường Cao đẳng Bách Nghệ TP. Hồ Chí Minh  
**Người thực hiện:** Trần Mộng Danh (MSSV: 25TH2534)  
**Giảng viên hướng dẫn:** TS. Phạm Thị Thu Thúy – Khoa Công nghệ Thông tin, Trường Đại học Nha Trang  

---

## 1. Tổng quan & Mục tiêu Giai đoạn Mức 1

Dự án giải quyết bài toán số hóa quy trình tiếp nhận hồ sơ trực tuyến (**1 bộ hồ sơ – tối đa 03 nguyện vọng**) thay thế quy trình thủ công trên giấy/Excel, đồng thời tích hợp dịch vụ **NLP Baseline** tự động phân loại thắc mắc của thí sinh để giảm tải cho cán bộ tuyển sinh.

Tuân thủ nguyên tắc **"Kế thừa tối thượng" (Single Source of Truth & Loose Coupling)** từ Giảng viên hướng dẫn:
* **Phạm vi Mức 1:** Hoàn thiện 100% hệ thống Web nghiệp vụ chạy thực tế, chuẩn hóa/ẩn danh hóa dữ liệu PII và huấn luyện mô hình NLP Baseline có đánh giá thực nghiệm.
* **Sẵn sàng cho Mức 2:** Thiết kế kiến trúc module/API tách biệt và tạo sẵn 3 bảng khung chờ trong CSDL (`TriThucOntology`, `TaiLieuRAG_VectorMeta`, `LichSuDanhGiaAI`) để nâng cấp lên **PhoBERT + Admissions Ontology + RAG** ở Chuyên đề tốt nghiệp mà không phải viết lại hệ thống từ đầu.

---

## 2. Kiến trúc Hệ thống & Cấu trúc Thư mục

Hệ thống được tổ chức theo kiến trúc **Loose Coupling** gồm 2 module chạy độc lập và giao tiếp qua RESTful API:

```text
DoAn_TuyenSinh_BachNghe/
│
├── WEBTUYENSINH_BACHNGHE/              # [Module 1] Web Portal (ASP.NET MVC 5 / .NET 4.8)
│   ├── WEBTUYENSINH_BACHNGHE.slnx
│   └── WEBTUYENSINH_BACHNGHE/
│       ├── Controllers/                # Account, HoSoTuyenSinh, TuVan, Dashboard
│       ├── Models/                     # Entity Framework 6 ánh xạ 21 bảng SQL Server
│       ├── Views/                      # Giao diện Razor & Dashboard KPI
│       └── Web.config                  # Cấu hình kết nối SQL Server & FastAPI BaseUrl
│
├── AI_Microservice_FastAPI/            # [Module 2] AI NLP Microservice (Python 3.10+ / FastAPI)
│   ├── artifacts/                      # Mô hình đóng gói từ Notebook 03
│   │   ├── vectorizer.joblib           # TfidfVectorizer (n-gram 1-2)
│   │   └── model_baseline.joblib       # Mô hình chiến thắng: Linear SVM (Calibrated)
│   ├── text_preprocessor.py            # Chuẩn hóa Unicode NFC & Ẩn danh 5 thẻ PII
│   ├── main.py                         # Endpoints: GET /health, POST /predict
│   ├── requirements.txt                # Danh sách thư viện cố định phiên bản
│   └── .env.example                    # Cấu hình ngưỡng tin cậy (CONFIDENCE_THRESHOLD=0.60)
│
├── NLP_Pipeline_Notebooks/             # [Module 3] Quy trình Khoa học Dữ liệu & Huấn luyện ML
│   ├── 01_data_audit.ipynb             # Kiểm toán dữ liệu thô (2.500 mẫu)
│   ├── 02_preprocess_anonymize.ipynb   # Ẩn danh PII, khử trùng lặp & chia Stratified 70/15/15
│   ├── 03_train_baseline.ipynb         # Huấn luyện & so sánh Logistic Regression vs Linear SVM
│   └── 04_evaluate.ipynb               # Đánh giá tập Test, Confusion Matrix & Error Analysis
│
└── Database_Docs/                      # [Module 4] Cơ sở dữ liệu & Tài liệu Thiết kế
    ├── schema_21_tables.sql            # Script khởi tạo 21 bảng SQL Server chuẩn 3NF
    └── SRS_BFD_UseCase_DFD_ERD.pdf     # Bộ tài liệu phân tích thiết kế & Data Dictionary
```

---

## 3. Các Kết quả Trọng tâm Đã Hoàn Thành (Đối chiếu Yêu cầu GVHD)

### A. Phân tích Thiết kế Hệ thống (SRS, RBAC, BFD, Use Case, DFD)
* **Đặc tả SRS & Ma trận RBAC:** Hoàn thiện yêu cầu chức năng (`FR-01` đến `FR-08`), phi chức năng (`NFR-01` đến `NFR-04`) và phân quyền CRUD chi tiết cho **5 nhóm vai trò**: `Thí sinh`, `Cán bộ Số hóa`, `Cán bộ Duyệt xét tuyển`, `Cán bộ Tư vấn`, và `Quản trị viên (Admin)`.
* **Mô hình hóa bằng PowerDesigner 16.7:**
  * **Sơ đồ Phân cấp Chức năng (BFD):** Phân rã 6 phân hệ chính (Quản trị & RBAC, Hồ sơ & Nguyện vọng, Duyệt & Xét tuyển, Lệ phí mô phỏng, Tra cứu & Thống kê, Trợ lý AI & NLP).
  * **Sơ đồ Use Case:** Mô hình hóa 6 tác nhân (gồm `<<system>> FastAPI_Microservice`), thiết lập đầy đủ quan hệ `<<include>>` (kiểm tra chỉ tiêu, gọi `/predict`, ghi Audit Log) và `<<extend>>` (bổ sung minh chứng khi trạng thái là *Cần bổ sung*).
  * **Sơ đồ Luồng dữ liệu (DFD):** Đầy đủ DFD Mức Ngữ cảnh, Mức 0 (5 kho dữ liệu `D1–D5`) và Mức 1 chi tiết cho từng tiến trình nghiệp vụ.

### B. Cơ sở Dữ liệu Quan hệ SQL Server (21 Bảng - Chuẩn 3NF)
Triển khai thành công script `schema_21_tables.sql` chia làm 3 phân hệ rõ ràng, kiểm tra toàn vẹn bằng `DBCC CHECKCONSTRAINTS` đạt **0 lỗi**:
1. **Nghiệp vụ Tuyển sinh Cốt lõi (9 bảng):** `ThiSinh`, `DotTuyenSinh`, `NganhDaoTao` (49 ngành/nghề thực tế), `ToHopXetTuyen`, `TrangThaiHoSo`, `HoSoTuyenSinh`, `NguyenVongDangKy`, `BangCapDiemSo`, `LePhiTuyenSinh`.
2. **Quản trị Hệ thống & Audit Log (6 bảng):** `PhongBan`, `CanBo`, `VaiTro`, `TaiKhoan` (mô hình polymorphic tách biệt Cán bộ/Thí sinh), `PhanQuyenChucNang`, `NhatKyHeThong`.
3. **Hỗ trợ AI, NLP & Bảng chờ Mức 2 (6 bảng):** `HoiThoaiChat`, `TinNhanChiTiet`, `NhanPhanLoaiNLP` (nạp cố định 5 nhãn chuẩn) và **3 bảng khung chờ Mức 2** (`TriThucOntology`, `TaiLieuRAG_VectorMeta`, `LichSuDanhGiaAI`).
* **Ràng buộc & Tối ưu:** Cài đặt `UNIQUE` (`MaHoSo`, `MaNganh`, `TenDangNhap`, `SoCCCD`, `(HoSoID, ThuTuNguyenVong)`), `CHECK (ThuTuNguyenVong IN (1,2,3))` và đánh `Non-Clustered Index` trên các khóa truy vấn chính (`MaHoSo`, `ThiSinhID`, `DotTuyenSinhID`, `NganhID`).

### C. Quản trị An toàn Dữ liệu PII & Pipeline Huấn luyện ML Baseline
* **Bộ Hướng dẫn Gán nhãn (Label Guideline):** Xây dựng quy tắc bao gồm/loại trừ, ví dụ mẫu và quy tắc phân xử ranh giới (Boundary Rules) cho **5 nhãn mục tiêu**: `Hoc_Phi`, `Xet_Tuyen_Ho_So`, `Nganh_Dao_Tao`, `Ky_Tuc_Xa_Hoc_Bong`, `Khac_Gop_Y`.
* **Quy trình Xử lý & Ẩn danh PII (`01_data_audit` & `02_preprocess_anonymize`):**
  * Thu thập **2.500 mẫu** câu hỏi thực tế từ FAQ, Fanpage và Hotline.
  * Áp dụng Regex ẩn danh **778 mẫu** chứa thông tin nhạy cảm sang 5 thẻ chuẩn: `[TEN]`, `[SDT]`, `[CCCD]`, `[EMAIL]`, `[DIA_CHI]`, lưu tách biệt hoàn toàn với CSDL nghiệp vụ.
  * Khử trùng lặp (loại bỏ 312 mẫu trùng) còn lại **2.188 mẫu sạch duy nhất**, chia tập **Stratified Split 70/15/15** (`Train`: 1.531 | `Val`: 328 | `Test`: 329) đảm bảo không rò rỉ dữ liệu.
* **Kết quả Thực nghiệm Mô hình Baseline (`03_train_baseline` & `04_evaluate`):**
  * Trích xuất đặc trưng **TF-IDF (`ngram_range=(1, 2)`, 2.614 đặc trưng)** chỉ fit trên tập Train.
  * So sánh trên tập Validation: **Linear SVM** đạt **Macro-F1 = 0.9458** (nhỉnh hơn Logistic Regression với Macro-F1 = 0.9429) nên được chọn làm mô hình chính thức.
  * Đánh giá độc lập trên tập **Test (329 mẫu chưa từng thấy)**:

| Chỉ số Đánh giá (Test Set) | Kết quả đạt được |
| :--- | :---: |
| **Accuracy** | **93.31%** |
| **Macro Precision** | **0.9338** |
| **Macro Recall** | **0.9338** |
| **Macro F1-Score** | **0.9332** |
| **Weighted F1-Score** | **0.9332** |

### D. Tích hợp Web ASP.NET MVC 5, FastAPI Microservice & Dashboard KPI
* **FastAPI Microservice (`POST /predict`):** Nạp sẵn `vectorizer.joblib` và `model_baseline.joblib`, tiền xử lý đồng bộ Unicode NFC + ẩn danh PII, trả về nhãn dự đoán và điểm tin cậy (`do_tin_cai`) trong thời gian **< 1.5 giây**. Áp dụng ngưỡng tin cậy `0.60` để kích hoạt cờ chuyển cán bộ (`can_chuyen_can_bo = true`) nhằm kiểm soát sai sót.
* **Tích hợp chịu lỗi (Graceful Degradation) trên ASP.NET MVC 5:** Sử dụng `static readonly HttpClient` kèm cơ chế `try-catch` fallback an toàn về nhãn `Khac_Gop_Y` nếu dịch vụ AI tạm ngắt; tra cứu động `NhanNLPID` theo chuỗi `MaNhan` trước khi lưu vào bảng `TinNhanChiTiet`.
* **Dashboard KPI:** Hiển thị trực quan tổng số hồ sơ tiếp nhận, tỷ lệ duyệt/trúng tuyển theo ngành (NV1–NV3), tỷ lệ hồ sơ cần bổ sung, thống kê số lượng câu hỏi theo 5 nhãn NLP và tỷ lệ phân loại đúng/sai.

---

## 4. Hướng dẫn Cài đặt & Khởi chạy Nhanh

### Bước 1: Khởi tạo Cơ sở Dữ liệu SQL Server
1. Mở SQL Server Management Studio (SSMS 2019/2022).
2. Mở và thực thi tệp `Database_Docs/schema_21_tables.sql` để tạo CSDL cùng 21 bảng, ràng buộc và dữ liệu danh mục chuẩn.

### Bước 2: Khởi chạy Python FastAPI Microservice (Cổng 8000)
```bash
cd AI_Microservice_FastAPI
python -m venv venv
venv\Scripts\activate
pip install -r requirements.txt
uvicorn main:app --host 0.0.0.0 --port 8000 --reload
```
* Kiểm tra trạng thái dịch vụ tại: `http://localhost:8000/health`
* Giao diện kiểm thử Swagger UI tại: `http://localhost:8000/docs`

### Bước 3: Khởi chạy Web Portal ASP.NET MVC 5
1. Mở tệp `WEBTUYENSINH_BACHNGHE/WEBTUYENSINH_BACHNGHE.slnx` bằng **Visual Studio 2022**.
2. Cập nhật chuỗi kết nối `DefaultConnection` trong `Web.config` trỏ tới instance SQL Server của máy bạn và đảm bảo `FastApiBaseUrl` là `http://localhost:8000`.
3. Nhấn **F5** (hoặc `Ctrl + F5`) để chạy ứng dụng Web trên IIS Express.

---

## 5. Lộ trình Kế thừa Lên Mức 2 (Chuyên đề Tốt nghiệp)
Toàn bộ hạ tầng Mức 1 sẽ được giữ nguyên để mở rộng sang Mức 2 với các đóng góp kỹ thuật chuyên sâu:
1. Xây dựng **Admissions Ontology (`.owl`)** trên Protégé (10–15 Competency Questions, kiểm thử nhất quán bằng HermiT và truy vấn SPARQL qua RDFLib).
2. Nâng cấp mô hình phân loại ý định lên **PhoBERT-base-v2 (Fine-tuned)** trên cùng bộ chia `train/val/test` cố định để đối sánh thực nghiệm.
3. Triển khai **RAG kết hợp Ontology (ChromaDB + LangChain)** trích dẫn điều khoản quy chế (`DieuKhoanQuyCheRef`), cơ chế từ chối chống ảo giác và thực hiện **Ablation Study** 5 thí nghiệm định lượng.
