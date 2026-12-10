# ĐỀ CƯƠNG NÂNG CẤP CHUYÊN ĐỀ TỐT NGHIỆP (GIAI ĐOẠN MỨC 2: AI/ML NÂNG CAO, ONTOLOGY & RAG)

**Tên đề tài:** Số hóa quy trình tiếp nhận hồ sơ tuyển sinh, xây dựng trợ lý tư vấn và phân loại phản hồi thí sinh bằng NLP kết hợp Ontology và RAG tại Trường Cao đẳng Bách Nghệ Tp. Hồ Chí Minh.  
**Sinh viên thực hiện:** Trần Mộng Danh — **MSSV:** 25TH2534  
**Giảng viên hướng dẫn:** TS. Phạm Thị Thu Thúy – TK Khoa Công nghệ Thông tin – Trường Đại học Nha Trang  
**Đơn vị áp dụng:** Trường Cao đẳng Bách Nghệ Tp. Hồ Chí Minh (BNHCM)  

---

## 1. NGUYÊN TẮC KẾ THỪA TỪ MỨC 1 SANG MỨC 2

Theo định hướng phân tách phạm vi đề tài thành hai mức của Giảng viên hướng dẫn:
1. **Kế thừa trọn vẹn hạ tầng Mức 1 (Không viết lại từ đầu):** Giữ nguyên kiến trúc tách rời (*Loose Coupling*) giữa cổng Web Portal **ASP.NET MVC 5 (.NET Framework 4.8)**, CSDL **SQL Server 21 bảng** (đã tạo sẵn 3 bảng chờ ở Nhóm 3: `TriThucOntology`, `TaiLieuRAG_VectorMeta`, `LichSuDanhGiaAI`), dịch vụ **Python FastAPI Microservice**, cùng bộ dữ liệu NLP đã ẩn danh PII (`train.csv`, `val.csv`, `test.csv` theo tỷ lệ 70/15/15 với `random_state=42`).
2. **Trọng tâm đóng góp kỹ thuật Mức 2:** Không chỉ bổ sung tính năng giao diện, Mức 2 tập trung giải quyết chiều sâu kỹ thuật gồm:
   - Xây dựng **Admissions Ontology** & **Knowledge Graph** chuẩn hóa quy chế tuyển sinh.
   - Nâng cấp mô hình phân loại văn bản từ TF-IDF Baseline lên **PhoBERT** (*fine-tuned*) và kết hợp ngữ cảnh Ontology.
   - Xây dựng hệ thống **Hybrid RAG (ChromaDB + Ontology)** có trích dẫn điều khoản quy chế (`DieuKhoanQuyCheRef`) và cơ chế kiểm soát ảo giác (*Hallucination Control / Fallback*).
   - Thực hiện **bộ 5 thí nghiệm định lượng & Ablation Study** đánh giá cả metric kỹ thuật lẫn metric nghiệp vụ thực tế tại Trường Cao đẳng Bách Nghệ TP.HCM.

---

## 2. XÂY DỰNG ADMISSIONS ONTOLOGY & KNOWLEDGE GRAPH (MỤC D)

### 2.1. Danh sách 15 Câu hỏi Năng lực (Competency Questions — CQs)
Trước khi thiết kế lược đồ Ontology trên Protégé, xác định bộ 15 CQs đại diện cho các tình huống truy vấn suy luận thực tế tại Trường CĐ Bách Nghệ TP.HCM:

| Mã CQ | Nhóm nghiệp vụ | Nội dung Câu hỏi Năng lực (Competency Question) | Đường dẫn suy luận Ontology (`Subject -> Predicate -> Object`) |
| :--- | :--- | :--- | :--- |
| **CQ-01** | Phương thức xét tuyển | Ngành Công nghệ thông tin (Cao đẳng) tuyển sinh theo những phương thức và tổ hợp xét tuyển nào trong năm học 2026–2027? | `AdmissionProgram(CNTT_CD)` → `hasAdmissionMethod` → `AdmissionMethod` + `belongsToRound` |
| **CQ-02** | Học phí | Mức học phí dự kiến một học kỳ/năm học của ngành Công nghệ kỹ thuật ô tô bậc Cao đẳng là bao nhiêu và áp dụng theo văn bản nào? | `AdmissionProgram(OTo_CD)` → `hasTuition` $\rightarrow$ `Tuition(tuitionAmount, academicYear)` $\rightarrow$ `governedByClause` |
| **CQ-03** | Hồ sơ & Minh chứng | Thí sinh đăng ký xét tuyển học bạ bậc Cao đẳng cần chuẩn bị những giấy tờ bắt buộc nào trong bộ hồ sơ? | `AdmissionMethod(XetHocBa_CD)` $\rightarrow$ `requiresDocument` $\rightarrow$ `RequiredDocument` |
| **CQ-04** | Đối tượng & Bậc học | Học sinh tốt nghiệp THCS (hệ Trung cấp 9+) đủ điều kiện đầu vào cho những ngành đào tạo nào của trường? | `CandidateGroup(TotNghiepTHCS)` $\leftarrow$ `appliesToCandidateGroup` $\leftarrow$ `EligibilityCondition` $\leftarrow$ `hasEligibilityCondition` $\leftarrow$ `AdmissionProgram` |
| **CQ-05** | Chính sách ưu tiên & Miễn giảm | Đối tượng học sinh tốt nghiệp THCS học tiếp lên trình độ Trung cấp được hưởng chính sách miễn giảm học phí nào theo quy chế? | `CandidateGroup(TotNghiepTHCS_TC)` $\rightarrow$ `hasPriorityPolicy` $\rightarrow$ `PriorityPolicy(NghiDinh81)` $\rightarrow$ `governedByClause` |
| **CQ-06** | Học bổng | Ngành Điện công nghiệp có áp dụng chính sách học bổng khuyến khích học tập hoặc học bổng doanh nghiệp nào cho tân sinh viên? | `AdmissionProgram(DienCN)` $\rightarrow$ `hasScholarship` $\rightarrow$ `Scholarship` $\rightarrow$ `governedByClause` |
| **CQ-07** | Đợt tuyển sinh & Hiệu lực | Đợt tuyển sinh Đợt 1 năm 2026 nhận hồ sơ từ ngày nào đến ngày nào và áp dụng cho những ngành nào? | `AdmissionRound(Dot1_2026)` (`effectiveFrom`, `effectiveTo`) $\leftarrow$ `belongsToRound` $\leftarrow$ `AdmissionProgram` |
| **CQ-08** | Quy định nguyện vọng | Mỗi bộ hồ sơ xét tuyển trực tuyến được đăng ký tối đa bao nhiêu nguyện vọng và nguyên tắc xét thứ tự NV1, NV2, NV3 ra sao? | `EligibilityCondition(QuyDinhNguyenVong)` $\rightarrow$ `governedByClause(Dieu8_QuyCheTS)` |
| **CQ-09** | Liên thông | Sinh viên tốt nghiệp trình độ Trung cấp muốn học liên thông lên Cao đẳng cần đáp ứng điều kiện văn bằng và giấy tờ gì? | `CandidateGroup(TotNghiepTrungCap)` $\rightarrow$ `hasEligibilityCondition` $\rightarrow$ `EligibilityCondition` + `requiresDocument` |
| **CQ-10** | Chỉ tiêu tuyển sinh | Chỉ tiêu tuyển sinh năm 2026 của ngành Kỹ thuật máy lạnh và điều hòa không khí (hệ Cao đẳng và Trung cấp) là bao nhiêu? | `AdmissionProgram(NhietLanh)` $\rightarrow$ `quota` + `academicYear` |
| **CQ-11** | Đối tượng chính sách | Thí sinh thuộc diện hộ nghèo, con thương binh liệt sĩ được hưởng chế độ ưu tiên điểm xét tuyển và miễn giảm phí như thế nào? | `CandidateGroup(DoiTuongChinhSach)` $\rightarrow$ `hasPriorityPolicy` $\rightarrow$ `PriorityPolicy` |
| **CQ-12** | Văn bằng tốt nghiệp | Sau khi hoàn thành chương trình đào tạo bậc Cao đẳng (2.5 năm), sinh viên được cấp danh hiệu văn bằng gì? | `AdmissionProgram(HeCaoDang)` $\rightarrow$ `governedByClause(QuyCheDaoTao_VanBang)` |
| **CQ-13** | Ngành đặc thù | Ngành Chăm sóc sắc đẹp hoặc Quản trị khách sạn có yêu cầu điều kiện bổ sung về sức khỏe hoặc ngoại hình không? | `AdmissionProgram(ChamSocSacDep)` $\rightarrow$ `hasEligibilityCondition` $\rightarrow$ `EligibilityCondition` |
| **CQ-14** | Thời hạn & Thủ tục nhập học | Thí sinh đã có trạng thái trúng tuyển cần hoàn tất thủ tục xác nhận nhập học trong thời hạn bao nhiêu ngày và nộp giấy tờ gì? | `AdmissionRound` $\rightarrow$ `requiresDocument(HoSoNhapHoc)` + `governedByClause(Dieu12_QuyCheTS)` |
| **CQ-15** | Căn cứ pháp lý | Toàn bộ quy định về điều kiện xét tuyển năm 2026 được trích xuất từ văn bản quy chế nào, điều khoản số mấy và đường dẫn nguồn ở đâu? | `RegulationClause` (`clauseNumber`) $\rightarrow$ `partOfDocument` $\rightarrow$ `RegulationDocument` (`sourceDocumentId`, `sourceUrl`) |

### 2.2. Thiết kế Schema Admissions Ontology (Chuẩn OWL 2)

#### A. Các Lớp chính (OWL Classes)
1. `AdmissionProgram` (`NganhDaoTao`): Danh mục 49 ngành/nghề đào tạo bậc Cao đẳng và Trung cấp của trường.
2. `AdmissionRound` (`DotTuyenSinh`): Các đợt tuyển sinh theo năm học.
3. `AdmissionMethod` (`PhuongThuc`): Phương thức xét tuyển (Xét học bạ THPT/THCS, Xét điểm thi tốt nghiệp THPT, Xét tuyển thẳng).
4. `EligibilityCondition` (`DieuKien`): Điều kiện đầu vào về văn bằng, điểm trung bình môn, ngưỡng đảm bảo chất lượng.
5. `RequiredDocument` (`GiayTo`): Danh mục minh chứng bắt buộc (Học bạ, Bằng tốt nghiệp/Giấy CNTN tạm thời, CCCD, Giấy xác nhận ưu tiên).
6. `Tuition` (`HocPhi`): Mức thu học phí theo ngành, bậc học và năm học.
7. `Scholarship` (`HocBong`): Các gói học bổng khuyến khích học tập, học bổng tài trợ doanh nghiệp.
8. `CandidateGroup` (`DoiTuong`): Phân nhóm đối tượng thí sinh (Tốt nghiệp THPT, Tốt nghiệp THCS 9+, Tốt nghiệp Trung cấp liên thông, Đối tượng chính sách).
9. `PriorityPolicy` (`UuTien`): Chính sách cộng điểm ưu tiên khu vực/đối tượng và chính sách cấp bù/miễn giảm học phí (Nghị định 81).
10. `RegulationDocument` (`VanBanQuyChe`): Văn bản quy chế tuyển sinh, thông báo học phí chính thức do nhà trường ban hành.
11. `RegulationClause` (`DieuKhoan`): Từng điều, khoản cụ thể trong văn bản quy chế (làm đơn vị dẫn nguồn giải thích).

#### B. Các Quan hệ đối tượng (Object Properties — kèm Domain & Range)
| Object Property | Domain | Range | Ý nghĩa ngữ nghĩa |
| :--- | :--- | :--- | :--- |
| `hasAdmissionMethod` | `AdmissionProgram` | `AdmissionMethod` | Ngành áp dụng phương thức xét tuyển nào |
| `hasEligibilityCondition` | `AdmissionProgram` | `EligibilityCondition` | Ngành yêu cầu điều kiện đầu vào nào |
| `requiresDocument` | `AdmissionMethod` $\cup$ `CandidateGroup` | `RequiredDocument` | Phương thức/đối tượng yêu cầu nộp giấy tờ gì |
| `hasTuition` | `AdmissionProgram` | `Tuition` | Ngành có mức học phí tương ứng |
| `hasScholarship` | `AdmissionProgram` | `Scholarship` | Ngành có chính sách học bổng áp dụng |
| `appliesToCandidateGroup` | `EligibilityCondition` $\cup$ `PriorityPolicy` | `CandidateGroup` | Điều kiện/chính sách áp dụng cho nhóm thí sinh nào |
| `governedByClause` | `owl:Thing` | `RegulationClause` | Mọi tri thức/quy định đều được căn cứ bởi điều khoản quy chế |
| `belongsToRound` | `AdmissionProgram` $\cup$ `AdmissionMethod` | `AdmissionRound` | Thuộc đợt tuyển sinh nào |
| `hasPriorityPolicy` | `CandidateGroup` | `PriorityPolicy` | Nhóm đối tượng được hưởng chính sách ưu tiên/miễn giảm nào |

#### C. Các Thuộc tính dữ liệu (Data Properties)
* `programCode` (`xsd:string` — Domain: `AdmissionProgram`)
* `programName` (`xsd:string` — Domain: `AdmissionProgram`)
* `tuitionAmount` (`xsd:decimal` — Domain: `Tuition`)
* `academicYear` (`xsd:string` — Domain: `Tuition` $\cup$ `AdmissionRound`)
* `effectiveFrom` (`xsd:date` — Domain: `AdmissionRound` $\cup$ `RegulationDocument`)
* `effectiveTo` (`xsd:date` — Domain: `AdmissionRound` $\cup$ `RegulationDocument`)
* `quota` (`xsd:integer` — Domain: `AdmissionProgram`)
* `sourceUrl` (`xsd:anyURI` — Domain: `RegulationDocument`)
* `clauseNumber` (`xsd:string` — Domain: `RegulationClause`)
* `sourceDocumentId` (`xsd:string` — Domain: `RegulationDocument`)

#### D. Axioms, Kiểm thử Tính nhất quán & Đồng bộ SQL Server
* **Axioms & Ràng buộc:** Khai báo phân cấp lớp con (`SubClassOf`), tính loại trừ hợp lý (`DisjointClasses` giữa `RegulationDocument` và `CandidateGroup`, giữa các bậc học loại trừ), ràng buộc miền (`Domain/Range`) và ràng buộc tồn tại (`someValuesFrom` cho `governedByClause` nhằm đảm bảo mọi fact quan trọng đều có nguồn trích dẫn). Không đặt ràng buộc cứng nhắc nếu quy chế thực tế có ngoại lệ.
* **Kiểm thử Reasoner & SPARQL:** Sử dụng **HermiT / Pellet** trên Protégé Desktop để kiểm tra tính nhất quán (*Consistency Check*, đảm bảo không phát sinh lớp rỗng `owl:Nothing`). Chuyển đổi toàn bộ 15 CQs thành **15 truy vấn SPARQL** chạy kiểm thử qua `RDFLib` và báo cáo thống kê số lượng Classes, Object Properties, Data Properties, Individuals, Axioms và tỷ lệ SPARQL queries trả lời chính xác.
* **Ánh xạ với bảng `TriThucOntology` trong SQL Server:** Xuất các bộ ba tri thức chuẩn hóa từ file `ontology/admissions.owl` vào bảng `TriThucOntology(TriThucID, ThucTheRoot, QuanHe, ThucTheTarget, DieuKhoanQuyCheRef, NgayCapNhat)` để Web Portal dễ dàng tra cứu và hiển thị đường dẫn suy luận.

---

## 3. KIẾN TRÚC PIPELINE HYBRID RAG + ONTOLOGY (MỤC E)

### 3.1. Sơ đồ Luồng Xử lý Kết hợp (Hybrid Retrieval & Grounded Generation)

```text
[Câu hỏi Thí sinh trên Web ASP.NET MVC 5]
                 │
                 ▼
┌────────────────────────────────────────────────────────────────────────────┐
│                   PYTHON FASTAPI SERVICE (MỨC 2 EXTENDED)                  │
│                                                                            │
│  1. Intent & Entity Extraction (POST /predict-intent)                      │
│     ├── PhoBERT-base-v2 phân loại 5 nhãn ý định + Confidence Score         │
│     └── Trích xuất thực thể (Tên ngành, Bậc học, Đối tượng, Năm học)      │
│                                                                            │
│  2. Ontology Constraint & SPARQL Lookup (POST /ontology-query)             │
│     ├── Truy vấn RDFLib trên admissions.owl (lấy Fact chuẩn xác 100%)      │
│     └── Sinh bộ lọc Metadata (ngành, năm học, loại quy chế, điều khoản)    │
│                                                                            │
│  3. Ontology-Filtered Vector Retrieval (POST /rag-query)                   │
│     ├── Tìm kiếm tương đồng Vector Top-K (k=5) trong ChromaDB              │
│     └── Lọc & Re-rank kết quả dựa trên ràng buộc từ bước Ontology          │
│                                                                            │
│  4. Evidence Gate & Grounded Generation (Chống ảo giác - Hallucination)    │
│     ├── Kiểm tra ngưỡng bằng chứng (Similarity Score & Ontology Fact)      │
│     ├── [Đủ bằng chứng] ──► Prompt ép trả lời bám sát Evidence + Citation  │
│     └── [Thiếu bằng chứng] ──► Trả câu từ chối chuẩn & Escalation Cán bộ   │
└────────────────────────────────────────────────────────────────────────────┘
                 │
                 ▼
[Lưu Log chi tiết & Cán bộ kiểm duyệt vào bảng LichSuDanhGiaAI (SQL Server)]
```

### 3.2. Chi tiết 7 Thành phần Kỹ thuật RAG + Ontology
1. **Ingestion (Nạp tài liệu chính thức):** Chỉ đưa vào chỉ mục các văn bản quy chế tuyển sinh, thông báo học phí, hướng dẫn nhập học chính thức có ngày hiệu lực rõ ràng. Chuyển đổi PDF/Word sang văn bản sạch và lưu siêu dữ liệu: `document_id`, `title`, `year`, `clause`, `page`, `effective_date`, `source_url`.
2. **Chunking (Phân mảnh theo cấu trúc điều khoản):** Phân tách ưu tiên theo ranh giới **Điều / Khoản / Mục** trước khi chia đoạn; kích thước mục tiêu **400–700 tokens**, phần gối đầu (**overlap**) **50–100 tokens**, tuyệt đối không cắt rời tiêu đề điều khoản khỏi nội dung. Thực nghiệm so sánh tối thiểu 2 cấu hình chunk (ví dụ: `400/50` vs `650/100`) để chọn cấu hình tối ưu.
3. **Embedding & Vector DB:** Mã hóa văn bản bằng mô hình nhúng tiếng Việt chuyên sâu (`bkai-foundation-models/vietnamese-bi-encoder` hoặc `BAAI/bge-m3`), lưu vào **ChromaDB** kèm toàn bộ metadata; đồng bộ mã tham chiếu `ChunkID` và `VectorIDInChroma` vào bảng `TaiLieuRAG_VectorMeta` trong SQL Server (không lưu vector thô dạng chuỗi dài trong SQL Server).
4. **Retrieval (Truy xuất lai):** So sánh 2 chế độ:
   - *Vector RAG Baseline:* Truy xuất thuần túy theo độ tương đồng cosine Top-$k$ ($k=5$).
   - *Ontology-RAG:* Sử dụng nhãn ý định và thực thể từ Ontology để lọc metadata (`year`, `programCode`, `clause`) và tái xếp hạng (*re-ranking*) các đoạn bằng chứng trước khi đưa vào bước sinh câu trả lời.
5. **Generation & Kiểm soát Ảo giác (Hallucination Guardrail):** Thiết kế System Prompt bắt buộc mô hình chỉ tổng hợp câu trả lời dựa trên tập bằng chứng (*Evidence*) được cung cấp và phải đính kèm trích dẫn `[Tên văn bản – Điều/Khoản]`. Nếu không có bằng chứng phù hợp hoặc điểm tin cậy thấp hơn ngưỡng an toàn, hệ thống bắt buộc trả về nguyên văn:  
   > *"Chưa đủ thông tin trong tài liệu hiện có, vui lòng chuyển cán bộ tuyển sinh"*  
   và gắn cờ chuyển cán bộ xử lý thay vì tự suy đoán.
6. **Liên kết hai chiều Ontology $\leftrightarrow$ RAG:** Ánh xạ thuộc tính `governedByClause` (`clauseNumber`, `sourceDocumentId`) trong `admissions.owl` với trường `clause` và `document_id` trong ChromaDB để kết hợp đồng thời suy luận logic (từ Ontology) và ngữ cảnh văn bản chi tiết (từ RAG).
7. **Logging Thực nghiệm:** Ghi nhận đầy đủ nhật ký mỗi lượt truy vấn gồm: `query`, `intent`, `entities`, `top_k_chunks`, `similarity_score`, `ontology_path`, `answer`, `citations`, `latency_ms` và kết quả kiểm duyệt của cán bộ (`TrangThaiPhanHoi`, `CauTraLoiHieuChinh`, `LoiAoGiac`) trong bảng `LichSuDanhGiaAI`.

---

## 4. NÂNG CẤP MÔ HÌNH PHOBERT & THỰC NGHIỆM NLP MỨC 2 (MỤC F)

### 4.1. Quy trình Huấn luyện & Protocol So sánh Công bằng
* **Cố định tập dữ liệu:** Sử dụng chính xác 3 tệp `train.csv` (70%), `val.csv` (15%), `test.csv` (15%) đã ẩn danh PII và khử trùng lặp từ Mức 1. Tuyệt đối không sử dụng tập `test.csv` trong quá trình chọn siêu tham số (*hyperparameter tuning*).
* **Tiền xử lý cho PhoBERT:** Thực hiện tách từ tiếng Việt (*word segmentation* bằng `pyvi` hoặc `underthesea`, ví dụ: `học_phí`, `xét_tuyển`) tương thích với bộ từ vựng của `vinai/phobert-base` / `vinai/phobert-base-v2`.
* **Cấu hình Fine-tuning:** Huấn luyện với `learning_rate` trong khoảng `2e-5` đến `5e-5`, `epochs = 3..5`, áp dụng **Early Stopping** theo chỉ số **Validation Macro-F1**, cố định và công bố `random_state` / seed.
* **So sánh 3 phương pháp (Làm rõ cơ chế Ontology):**
  1. *Phương pháp 1 (Baseline Mức 1):* TF-IDF + Logistic Regression / Linear SVM.
  2. *Phương pháp 2:* PhoBERT-base-v2 (Fine-tuned thuần văn bản).
  3. *Phương pháp 3:* **PhoBERT + Ontology Context** — làm rõ cơ chế tác động thực chất của Ontology ở 2 khâu: (i) *Entity-aware Context Augmentation* (nối thêm thẻ thực thể nhận diện từ từ điển Ontology như `[NGANH_CD]`, `[HE_9_PLUS]`, `[CHINH_SACH_ND81]` vào đầu câu trước khi đưa qua PhoBERT) và (ii) *Ontology Rule Calibration* (hiệu chỉnh xác suất dự đoán khi câu hỏi chứa thực thể đặc thù thuộc miền quy chế).

### 4.2. Phân tích Lỗi Chuyên sâu (Error Analysis)
Chọn **30–50 mẫu dự đoán sai hoặc độ tin cậy thấp** trên tập kiểm thử để phân loại nguyên nhân thành 6 nhóm lỗi:
1. Câu hỏi đa ý định (*Multi-intent*, ví dụ hỏi gộp cả học phí lẫn ký túc xá).
2. Câu hỏi ngắn, thiếu ngữ cảnh (*Underspecified*).
3. Từ viết tắt, tiếng lóng của học sinh THPT/THCS (*"hb", "tc 9+", "ktx", "cntt"*).
4. Nhầm lẫn giữa hai nhãn có ranh giới ngữ nghĩa gần nhau (`Xet_Tuyen_Ho_So` vs `Nganh_Dao_Tao`).
5. Mẫu thuộc nhóm dữ liệu hiếm (*Long-tail entities*).
6. Câu hỏi ngoài phạm vi tuyển sinh (*Out-of-scope*).

---

## 5. BỘ 5 THÍ NGHIỆM BẮT BUỘC & ABLATION STUDY (MỤC G)

| Mã TN | Tên Thí nghiệm | Đối tượng So sánh / Cấu hình | Chỉ số Đánh giá (Metrics) |
| :--- | :--- | :--- | :--- |
| **TN-01** | **Phân loại Ý định NLP** | `TF-IDF + LR` vs `TF-IDF + LinearSVC` vs `PhoBERT-base-v2` vs `PhoBERT + Ontology Context` (chạy trên cùng tập `test.csv`, báo cáo Mean $\pm$ Std qua nhiều seed). | Accuracy, Precision, Recall, **Macro F1-Score**, Confusion Matrix. |
| **TN-02** | **Truy xuất Tri thức (Retrieval)** | `Vector RAG thuần túy (Top-k)` vs `Ontology-filtered / Re-ranked RAG` trên tập câu hỏi kiểm thử đã gán sẵn điều khoản quy chế chuẩn. | **Recall@k** ($k=1,3,5$), **MRR**, **nDCG@k**. |
| **TN-03** | **Chất lượng Câu trả lời & Dẫn nguồn** | Đánh giá câu trả lời sinh ra từ hệ thống; mời **02 cán bộ tuyển sinh** độc lập chấm chéo trên tập mẫu kiểm định để đối chiếu với đánh giá tự động. | **Answer Correctness**, **Citation Correctness / Groundedness**, Tỷ lệ từ chối đúng khi thiếu bằng chứng. |
| **TN-04** | **Ablation Study (Cắt bỏ thành phần)** | (1) Bỏ module Ontology; (2) Bỏ lọc Metadata; (3) Thay đổi $k \in \{3, 5, 8\}$; (4) Thay đổi Chunk size (`400/50` vs `650/100`); (5) Bỏ bước phân loại Intent. | Mức độ suy giảm của Recall@k, Groundedness và Macro-F1 khi loại bỏ từng thành phần. |
| **TN-05** | **Hiệu quả Nghiệp vụ Thực tế** | Đo lường trực tiếp trên môi trường triển khai thử nghiệm tại đơn vị (không cam kết ước lượng cảm tính, báo cáo số liệu đo thực tế). | Thời gian phản hồi trung bình (mục tiêu kỹ thuật $< 5$ giây), Tỷ lệ tự động hóa thành công, Tỷ lệ Escalation chuyển cán bộ, Tỷ lệ câu trả lời cần cán bộ hiệu chỉnh. |

---

## 6. KIẾN TRÚC CHƯƠNG TRÌNH, CẤU TRÚC MÃ NGUỒN & CÔNG CỤ (MỤC H, I, J)

### 6.1. Cấu trúc Thư mục Mã nguồn Chuẩn hóa (Reproducibility)

```text
WEBTUYENSINH_BACHNGHE_SOLUTION/
├── WebPortal_ASPNET_MVC5/             # Kế thừa Mức 1 + Nâng cấp giao diện Trích dẫn & Kiểm duyệt AI
│   ├── Controllers/                   # HoSoTuyenSinh, XetTuyen, TuVan, Dashboard, QuanTri
│   ├── Models/                        # Entity Framework (.edmx 21 bảng) & ViewModels
│   └── Views/                         # Giao diện Web + Chat hiển thị Citation + Dashboard KPI
├── AI_Microservice_FastAPI/           # Dịch vụ AI độc lập (Python 3.10+)
│   ├── app/
│   │   └── main.py                    # Endpoints: /health, /predict-intent, /ontology-query, /rag-query
│   ├── ontology/
│   │   ├── admissions.owl             # Lược đồ Admissions Ontology thiết kế trên Protégé
│   │   ├── ontology_service.py        # Load & suy luận với RDFLib / Owlready2
│   │   └── sparql/                    # 15 tệp truy vấn .rq tương ứng 15 Competency Questions
│   ├── rag/
│   │   ├── ingest.py                  # Trích xuất văn bản quy chế PDF/DOCX + metadata
│   │   ├── chunk.py                   # Phân mảnh theo Điều/Khoản (400–700 tokens, overlap 50–100)
│   │   ├── embed.py                   # Nhúng vector tiếng Việt & nạp vào ChromaDB
│   │   ├── ontology_filter.py         # Ánh xạ thực thể Ontology -> bộ lọc metadata ChromaDB
│   │   ├── retrieve.py                # Truy xuất lai Top-K & Re-ranking
│   │   ├── generate.py                # Sinh câu trả lời có dẫn nguồn + Fallback chống ảo giác
│   │   └── evaluate_rag.py            # Đánh giá Recall@k, MRR, nDCG@k, Groundedness
│   ├── ml/
│   │   ├── data/                      # Dataset đã ẩn danh PII (train.csv, val.csv, test.csv)
│   │   ├── notebooks/                 # 01_data_audit -> 04_evaluate (Mức 1) + 05_phobert_ablation (Mức 2)
│   │   ├── src/
│   │   │   ├── preprocess.py          # Chuẩn hóa Unicode, ẩn danh PII, tách từ pyvi/underthesea
│   │   │   ├── train_baseline.py      # TF-IDF + Logistic Regression / Linear SVM
│   │   │   ├── train_phobert.py       # Fine-tune PhoBERT-base-v2
│   │   │   └── evaluate.py            # Xuất bảng metric, Confusion Matrix & Error Analysis
│   │   └── artifacts/                 # Lưu model weights (không commit file lớn/PII lên Git)
│   ├── requirements.txt               # Danh sách thư viện cố định phiên bản
│   ├── .env.example                   # Mẫu biến môi trường (tuyệt đối không lộ API key/mật khẩu)
│   └── README.md                      # Hướng dẫn cài đặt, tái lập thí nghiệm và vận hành
└── Database_SQLServer/
    └── schema_and_seed_21_tables.sql  # Script tạo 21 bảng 3NF + Index + Dữ liệu mẫu ẩn danh
```

### 6.2. Danh mục Công cụ & Tài liệu Tham chiếu Chính thức (Mục I)
* **Thiết kế & Lý luận Ontology:** Protégé Desktop (`https://protege.stanford.edu/software/`), Ontology Development 101 (`https://protege.stanford.edu/support/`), HermiT Reasoner, RDFLib (`https://rdflib.readthedocs.io/`), Owlready2 (`https://owlready2.readthedocs.io/`).
* **Mô hình Ngôn ngữ & ML:** PhoBERT-base (`https://huggingface.co/vinai/phobert-base`), PhoBERT-base-v2 (`https://huggingface.co/vinai/phobert-base-v2`), Hugging Face Transformers (`https://huggingface.co/docs/transformers/`), Scikit-learn (`https://scikit-learn.org/stable/`).
* **Vector Database & Microservice:** ChromaDB (`https://docs.trychroma.com/`), FastAPI (`https://fastapi.tiangolo.com/tutorial/`).

### 6.3. Checklist Hồ sơ Bàn giao Chuyển tiếp lên Chuyên đề Tốt nghiệp (Mục J)
- [x] **01.** Source code Web ASP.NET MVC 5 + Python FastAPI tổ chức theo module và có `README.md`.
- [x] **02.** File SQL tạo CSDL 21 bảng (`schema_21_tables.sql`) + dữ liệu demo đã ẩn danh PII.
- [x] **03.** Tài liệu SRS, sơ đồ phân cấp chức năng BFD, Use Case, DFD (Mức ngữ cảnh, Mức 0, Mức 1), ERD và Data Dictionary.
- [x] **04.** Dataset NLP đã ẩn danh + Label Guideline 5 nhãn + thống kê phân bố nhãn.
- [x] **05.** Bộ 4 Jupyter Notebooks baseline + artifacts `.joblib` + bảng metric + Confusion Matrix + phân tích lỗi.
- [x] **06.** Video/demo luồng end-to-end của Mức 1 (Câu hỏi $\rightarrow$ `/predict` $\rightarrow$ SQL Server $\rightarrow$ Kiểm duyệt $\rightarrow$ Dashboard KPI).
- [x] **07.** Đề cương nâng cấp Mức 2 hoàn chỉnh (`DE_CUONG_NANG_CAP_MUC_2.md`) gồm 15 Competency Questions, Schema Admissions Ontology, kiến trúc Hybrid RAG + PhoBERT và kế hoạch thực nghiệm 5 thí nghiệm / Ablation Study.
