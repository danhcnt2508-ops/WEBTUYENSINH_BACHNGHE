# HỆ THỐNG SỐ HÓA QUY TRÌNH TIẾP NHẬN HỒ SƠ TUYỂN SINH, XÂY DỰNG TRỢ LÝ TƯ VẤN VÀ PHÂN LOẠI PHẢN HỒI THÍ SINH BẰNG NLP KẾT HỢP ONTOLOGY VÀ RAG TẠI TRƯỜNG CAO ĐẲNG BÁCH NGHỆ TP. HỒ CHÍ MINH

> **Đề tài Thực tập ngành – Mức 1 (Nền tảng lõi & Tích hợp NLP Microservice)**  
> **Đơn vị áp dụng:** Trường Cao đẳng Bách Nghệ TP.HCM  
> **Sinh viên thực hiện:** Trần Mộng Danh (`25TH2534`)  
> **Giảng viên hướng dẫn:** TS. Phạm Thị Thu Thúy  
> **Thời gian thực hiện:** 09/2026 – 12/2026

---

## 1. Tổng quan bài toán & Phạm vi

Trong mùa cao điểm tuyển sinh, bộ phận tư vấn thường xuyên quá tải trước lượng lớn câu hỏi lặp lại từ thí sinh qua nhiều kênh (FAQ website, Fanpage, Hotline), đồng thời việc quản lý hồ sơ thủ công dễ phát sinh sai sót, nộp trùng hồ sơ và khó theo dõi trạng thái xử lý theo thời gian thực.

Đề tài xây dựng **Hệ thống Quản lý Tuyển sinh Trực tuyến tích hợp AI** theo hướng **kết nối lỏng (Loose Coupling)** giữa cổng nghiệp vụ web và dịch vụ suy luận NLP:

* **Phạm vi Mức 1 (Đã hoàn thành):**
  * Cổng tuyển sinh trực tuyến cho thí sinh (xem ngành đào tạo, nộp hồ sơ trực tuyến, thanh toán lệ phí mô phỏng, tra cứu trạng thái bằng khóa kép, gửi câu hỏi tư vấn).
  * Phân hệ quản trị & xét tuyển cho cán bộ (phân quyền RBAC, duyệt hồ sơ, lưu vết kiểm toán Audit Log, Dashboard KPI, đánh giá phản hồi AI theo cơ chế *Human-in-the-loop*).
  * Microservice AI/NLP sử dụng **TF-IDF + Linear SVM** để phân loại tự động 5 nhóm ý định câu hỏi, ẩn danh PII trước khi xử lý và kích hoạt cơ chế **Fallback** khi độ tin cậy thấp.
* **Định hướng mở rộng Mức 2 (Kế thừa nguyên vẹn CSDL):**
  * Nâng cấp sang mô hình ngôn ngữ chuyên sâu tiếng Việt (`PhoBERT-base-v2`), tích hợp **Admissions Ontology**, **RAG + ChromaDB** và trích dẫn căn cứ quy chế (`DieuKhoanQuyCheRef`) mà không làm phá vỡ cấu trúc CSDL và luồng nghiệp vụ lõi của Mức 1.

---

## 2. Kiến trúc hệ thống & Cấu trúc thư mục

### 2.1. Công nghệ sử dụng

| Tầng | Công nghệ | Vai trò chính |
| :--- | :--- | :--- |
| **Web Portal** | ASP.NET MVC 5 (.NET Framework 4.8) | Xử lý nghiệp vụ tuyển sinh, giao diện thí sinh & cán bộ |
| **ORM** | Entity Framework 6 (Database-First / Code mapping) | Ánh xạ và thao tác an toàn với SQL Server |
| **Cơ sở dữ liệu** | SQL Server 2019 / 2022 | Lưu trữ 21 bảng chuẩn 3NF, ràng buộc cứng, Trigger, Stored Procedure |
| **AI/NLP Microservice** | Python FastAPI + scikit-learn + joblib | Tiền xử lý ẩn danh PII, trích xuất TF-IDF, suy luận Linear SVM qua REST API |
| **Giao tiếp liên dịch vụ** | HTTP REST/JSON (`POST /predict`, `GET /health`) | Đảm bảo kiến trúc Loose Coupling giữa .NET và Python |

### 2.2. Cấu trúc thư mục dự án

```text
TuyenSinhAI_Muc1/
├── TuyenSinhWeb/                        # Ứng dụng Web ASP.NET MVC 5 (.NET 4.8)
│   ├── Controllers/                     # Đầy đủ 10 Controllers nghiệp vụ & quản trị
│   │   ├── HomeController.cs            # Trang chủ, thông tin chung & thống kê truy cập
│   │   ├── AccountController.cs         # Đăng nhập, đăng xuất, quản lý phiên RBAC
│   │   ├── NganhDaoTaoController.cs     # Danh mục ngành nghề, chỉ tiêu, tổ hợp xét tuyển
│   │   ├── HoSoTuyenSinhController.cs   # Nộp hồ sơ trực tuyến, kiểm tra ràng buộc trùng
│   │   ├── LePhiController.cs           # Xác nhận/thanh toán lệ phí mô phỏng (30.000 VNĐ)
│   │   ├── XetTuyenController.cs        # Tiếp nhận, rà soát và duyệt kết quả xét tuyển
│   │   ├── TraCuuController.cs          # Tra cứu hồ sơ bằng khóa kép (MaHoSo + SoCCCD)
│   │   ├── QuanTriController.cs         # Quản lý tài khoản, vai trò, đợt tuyển sinh, Audit Log
│   │   ├── DashboardController.cs       # Báo cáo KPI tuyển sinh & thống kê phân loại AI
│   │   └── TuVanController.cs           # Giao tiếp FastAPI /predict, Fallback & đánh giá AI
│   ├── Filters/
│   │   └── RbacAuthorizeAttribute.cs    # Bộ lọc kiểm soát phân quyền theo vai trò
│   ├── Helpers/
│   │   └── SecurityHelper.cs            # Hỗ trợ bảo mật, kiểm soát truy cập & băm mật khẩu
│   ├── Models/                          # Thực thể EF6 ánh xạ từ SQL Server (21 bảng)
│   └── Views/                           # Giao diện Razor cho Thí sinh & Cán bộ
├── NLP_Service/                         # Microservice AI/NLP (Python FastAPI)
│   ├── main.py                          # Khởi tạo FastAPI, endpoints /health, /predict, /docs
│   ├── pii_sanitizer.py                 # Ẩn danh PII (5 thẻ) & bảo toàn Whitelist địa danh
│   ├── models/                          # File mô hình đã huấn luyện (.joblib)
│   └── requirements.txt                 # Thư viện Python phụ thuộc
└── Database/
    └── schema_sqlserver.sql             # Kịch bản tạo 21 bảng, Constraint, Trigger, SP
```

---

## 3. Kết quả trọng tâm đã hoàn thành

### 3.1. Phân tích & Thiết kế hệ thống (SRS ISO/IEC/IEEE 29148)
* Đặc tả đầy đủ yêu cầu hệ thống gồm:
  * **Yêu cầu chức năng:** `FR-01` đến `FR-08`.
  * **Yêu cầu phi chức năng:** `NFR-01` đến `NFR-04`.
  * **Quy tắc nghiệp vụ:** `BR-01` đến `BR-12`.
  * **Ràng buộc kỹ thuật & nghiệp vụ:** `CON-01` đến `CON-06`.
  * **Giả định & phụ thuộc:** `ASM-01` đến `ASM-06`.
* Hoàn thiện bộ mô hình phân tích thiết kế: **BFD** (sơ đồ phân cấp chức năng), **Use Case**, **DFD** (Mức Ngữ cảnh, Mức 0 và Mức 1).

### 3.2. Cơ sở dữ liệu SQL Server (21 bảng chuẩn 3NF)
Thiết kế chia làm 3 nhóm rõ ràng, sẵn sàng mở rộng lên Mức 2 mà không phải tái cấu trúc:
* **9 bảng nghiệp vụ lõi** (đợt tuyển sinh, ngành đào tạo, thí sinh, hồ sơ, nguyện vọng, lệ phí, kết quả xét tuyển...).
* **6 bảng quản trị, RBAC & Audit Log** (người dùng, vai trò, phân quyền, nhật ký thay đổi dạng JSON...).
* **6 bảng AI/NLP & 3 bảng chờ Mức 2** (lịch sử hội thoại/tư vấn, đánh giá AI `LichSuDanhGiaAI`, nhãn ý định và cấu trúc dự phòng cho Ontology/RAG).

**Các cơ chế & ràng buộc nổi bật ở tầng CSDL:**
* **Khóa toàn vẹn cứng:** Kết hợp `UNIQUE`, `CHECK` và Trigger `trg_ChongNopTrungHoSoTheoDot` để đảm bảo nguyên tắc **1 thí sinh – 1 hồ sơ hiệu lực** trong mỗi đợt tuyển sinh.
* **Tra cứu khóa kép:** Thí sinh chỉ được xem chi tiết hồ sơ khi cung cấp đồng thời `MaHoSo` + `SoCCCD`.
* **Thanh toán lệ phí mô phỏng:** Chuẩn hóa mức lệ phí `30.000 VNĐ` phục vụ kiểm thử trọn vẹn luồng nghiệp vụ.
* **Bộ đếm truy cập thực tế:** Quản lý qua bảng `ThongKeTruyCap` và Stored Procedure `sp_CapNhatVaLayThongKeTruyCap`.
* **Audit Log JSON:** Ghi vết chi tiết các thao tác thay đổi dữ liệu quan trọng phục vụ truy vết và kiểm toán.

### 3.3. Pipeline dữ liệu NLP & Kết quả thực nghiệm

#### Làm sạch dữ liệu & Chia tập (Stratified Split 70/15/15, `random_state=42`)

| Chỉ số | Giá trị | Ghi chú |
| :--- | :---: | :--- |
| **Tổng mẫu thô ban đầu** | `2.500` | FAQ: `973` \| Fanpage: `768` \| Hotline: `759` |
| **Số mẫu được ẩn danh PII** | `661 / 2.500` | Chuẩn hóa sang 5 thẻ `[TEN]`, `[SDT]`, `[CCCD]`, `[EMAIL]`, `[DIA_CHI]` |
| **Số mẫu trùng lặp bị loại bỏ** | `270` | Lọc trùng sau khi làm sạch và ẩn danh |
| **Tổng mẫu sạch duy nhất** | `2.230` | Dùng để huấn luyện và đánh giá |
| **Tập Train / Validation / Test** | `1.561 / 334 / 335` | Tỷ lệ 70% / 15% / 15% (Stratified) |
| **Số đặc trưng TF-IDF** | `2.635` | Cấu hình `ngram_range=(1, 2)` |

**5 nhãn ý định chuẩn hóa:** `Hoc_Phi`, `Xet_Tuyen_Ho_So`, `Nganh_Dao_Tao`, `Ky_Tuc_Xa_Hoc_Bong`, `Khac_Gop_Y`.

#### So sánh mô hình trên tập Validation (334 mẫu)

| Mô hình | Validation Accuracy | Validation Macro-F1 | Trạng thái |
| :--- | :---: | :---: | :--- |
| **Linear SVM** | **`0.9371`** | **`0.9372`** | **Được chọn triển khai** |
| Logistic Regression | `0.9192` | `0.9177` | Đối chứng |

#### Kết quả đánh giá độc lập của Linear SVM trên tập Test (335 mẫu)

| Chỉ số đánh giá | Kết quả |
| :--- | :---: |
| **Accuracy** | **`95.52%` (`0.9552`)** |
| **Macro Precision** | `0.9554` |
| **Macro Recall** | `0.9570` |
| **Macro F1-Score** | **`0.9560`** |
| **Weighted F1** | `0.9551` |

### 3.4. Tích hợp FastAPI, Bảo mật PII & Human-in-the-loop
* Cổng Web MVC gửi yêu cầu tới endpoint `POST /predict` kèm văn bản câu hỏi.
* **Ẩn danh PII thông minh:** Tự động phát hiện và thay thế thông tin cá nhân bằng 5 thẻ chuẩn `[TEN]`, `[SDT]`, `[CCCD]`, `[EMAIL]`, `[DIA_CHI]`, đồng thời **giữ lại Whitelist địa danh** cần thiết cho ngữ cảnh tư vấn.
* **Ngưỡng Fallback `< 0.60`:** Khi độ tin cậy dự đoán thấp hơn `0.60`, hệ thống tự động gắn cờ chuyển tiếp cho cán bộ tư vấn thay vì trả lời tự động thiếu chắc chắn.
* **Human-in-the-loop:** Cán bộ kiểm duyệt và hiệu chỉnh nhãn trực tiếp trên bảng `LichSuDanhGiaAI`, tạo nguồn dữ liệu chất lượng cho các vòng huấn luyện lại.
* **Dashboard KPI:** Trực quan hóa tiến độ hồ sơ, lệ phí, phân bố nhóm câu hỏi và tỷ lệ kích hoạt Fallback theo thời gian thực.

---

## 4. Tổng hợp kiểm thử (RTM) & Hiệu năng thực tế

### 4.1. Ma trận truy vết yêu cầu & Kịch bản kiểm thử (38 Test Cases)

| Nhóm kiểm thử | Tổng số TC | Trạng thái | Ghi chú |
| :--- | :---: | :---: | :--- |
| **Các chức năng Mức 1** | `36` | **36 Pass** | Đạt toàn bộ nghiệp vụ lõi, bảo mật RBAC, ràng buộc DB và tích hợp AI |
| **Định hướng mở rộng Mức 2** | `02` | **Planned** | `TC-27` và `TC-34` (dành cho PhoBERT/RAG/Ontology ở giai đoạn tiếp theo) |
| **Tổng cộng** | **`38`** | **36 Pass / 2 Planned** | Không còn lỗi nghiêm trọng mở ở phạm vi Mức 1 |

### 4.2. Chỉ số hiệu năng & độ tin cậy đo thực tế

| Chỉ số | Kết quả đo thực tế | Ngưỡng mục tiêu | Đánh giá |
| :--- | :---: | :---: | :---: |
| **Độ trễ API `POST /predict`** | `0.08 – 0.14 giây` | `< 1.50 giây` | Đạt |
| **Độ trễ Web Portal** | `0.35 – 0.72 giây` | `< 2.00 giây` | Đạt |
| **Tỷ lệ kích hoạt Fallback đúng** | `94.0%` | Cao & ổn định | Đạt |
| **Tỷ lệ làm sạch PII** | `100%` | `100%` | Đạt |

---

## 5. Hướng dẫn cài đặt & Khởi chạy nhanh

### 5.1. Thiết lập Cơ sở dữ liệu
1. Mở SQL Server Management Studio (SSMS) kết nối tới SQL Server 2019/2022.
2. Chạy script khởi tạo CSDL tại `Database/schema_sqlserver.sql` để tạo đủ 21 bảng, Constraint, Trigger `trg_ChongNopTrungHoSoTheoDot` và Stored Procedure `sp_CapNhatVaLayThongKeTruyCap`.

### 5.2. Khởi chạy Python FastAPI Microservice
```bash
cd NLP_Service
pip install -r requirements.txt
uvicorn main:app --host 0.0.0.0 --port 8000 --reload
```
* **Swagger UI (tài liệu tương tác):** `http://localhost:8000/docs`

### 5.3. Kiểm thử nhanh API bằng `curl`

**1. Kiểm tra trạng thái dịch vụ (`GET /health`):**
```bash
curl -X GET "http://localhost:8000/health"
```

**2. Kiểm thử phân loại ý định & ẩn danh PII (`POST /predict`):**
```bash
curl -X POST "http://localhost:8000/predict" \
  -H "Content-Type: application/json" \
  -d '{"text": "Em là Nguyễn Văn A, SĐT 0901234567 muốn hỏi học phí ngành CNTT tại TP.HCM"}'
```

### 5.4. Khởi chạy Web Portal ASP.NET MVC 5
1. Mở solution bằng Visual Studio (hỗ trợ .NET Framework 4.8).
2. Cập nhật chuỗi kết nối SQL Server và địa chỉ `FastAPI` (`http://localhost:8000`) trong `Web.config`.
3. Nhấn **F5** để chạy cổng tuyển sinh.

---

## 6. Hạn chế hiện tại & Lộ trình nâng cấp Mức 2

### Hạn chế ở Mức 1
* Mô hình tuyến tính dựa trên **TF-IDF (n-gram)** còn gặp khó khăn với các câu hỏi có nhiều ý định chồng lấn, câu viết tắt tự do hoặc phụ thuộc sâu vào ngữ cảnh quy chế.
* Cơ chế phản hồi hiện tại dừng ở mức **phân loại ý định + gợi ý câu trả lời mẫu**, chưa tự động sinh câu trả lời có dẫn chiếu điều khoản quy chế.

### Lộ trình nâng cấp Mức 2
1. Xây dựng **Admissions Ontology** để chuẩn hóa tri thức tuyển sinh (ngành học, điều kiện xét tuyển, tổ hợp, học bổng).
2. Thay thế hoặc song song hóa bộ phân loại bằng **`PhoBERT-base-v2`** nhằm nắm bắt sâu ngữ nghĩa tiếng Việt.
3. Tích hợp kiến trúc **RAG (Retrieval-Augmented Generation) + ChromaDB** để truy xuất ngữ cảnh chính xác từ văn bản quy chế.
4. Bổ sung trường trích dẫn pháp lý/quy chế **`DieuKhoanQuyCheRef`** trong phản hồi tư vấn giúp tăng tính minh bạch và tin cậy.