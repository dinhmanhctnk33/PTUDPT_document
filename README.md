# Tổng hợp kiến thức – Phát triển ứng dụng phân tán (`K23.K1.D2.2627.CNTT K23H`)

Tài liệu tham chiếu học tập và kỹ thuật tổng hợp từ **Bài 1**, **Bài 2** và **Bài 3** trên [LMS ICTU](https://lms.ictu.edu.vn/#), bám sát nội dung học phần và ngữ cảnh triển khai hệ thống phân tán (dự án **EduSubmit**).

> **Phạm vi dữ liệu:** Các mục gắn thẻ `[Tài liệu LMS]` bám sát nội dung học phần hiện tại; các mục gắn thẻ `[Chuyên sâu & Kiến trúc]` mở rộng kiến thức chuyên sâu chuẩn mực và đặc tả kỹ thuật triển khai cấp hệ thống.

---

## Mục lục

* [1. Bài 1: Tổng quan hệ thống phân tán và các mô hình trao đổi thông điệp (MEP)](#1-bài-1-tổng-quan-hệ-thống-phân-tán-và-các-mô-hình-trao-đổi-thông-điệp-mep)
  * [1.1. Bản chất hệ thống phân tán và ứng dụng phân tán](#11-bản-chất-hệ-thống-phân-tán-và-ứng-dụng-phân-tán)
  * [1.2. Monolithic vs. Ứng dụng phân tán](#12-monolithic-vs-ứng-dụng-phân-tán)
  * [1.3. Các mô hình trao đổi thông điệp (MEP) chuẩn](#13-các-mô-hình-trao-đổi-thông-điệp-mep-chuẩn)
  * [1.4. Kiến thức chuyên sâu về giao tiếp liên tiến trình và độ tin cậy](#14-kiến-thức-chuyên-sâu-về-giao-tiếp-liên-tiến-trình-và-độ-tin-cậy)
  * [1.5. Lát cắt đầu tiên của EduSubmit (CLI + HTTP API)](#15-lát-cắt-đầu-tiên-của-edusubmit-cli--http-api)
* [2. Bài 2: Xây dựng RESTful API cho tương tác máy khách–máy chủ](#2-bài-2-xây-dựng-restful-api-cho-tương-tác-máy-kháchmáy-chủ)
  * [2.1. Truyền thông đồng bộ và cấu trúc thông điệp HTTP](#21-truyền-thông-đồng-bộ-và-cấu-trúc-thông-điệp-http)
  * [2.2. Thiết kế URI, phương thức HTTP và mã trạng thái chuẩn](#22-thiết-kế-uri-phương-thức-http-và-mã-trạng-thái-chuẩn)
  * [2.3. DTO, ranh giới hợp đồng và tiến hóa lược đồ (Schema Evolution)](#23-dto-ranh-giới-hợp-đồng-và-tiến-hóa-lược-đồ-schema-evolution)
  * [2.4. Stateless, Content Negotiation và Observability](#24-stateless-content-negotiation-và-observability)
  * [2.5. Xử lý lỗi phía máy khách (CLI / HTTP Client) và đặc tả JSON](#25-xử-lý-lỗi-phía-máy-khách-cli--http-client-và-đặc-tả-json)
* [3. Bài 3: Giao tiếp thời gian thực với SignalR](#3-bài-3-giao-tiếp-thời-gian-thực-với-signalr)
  * [3.1. Ba mô hình MEP trong giao tiếp thời gian thực](#31-ba-mô-hình-mep-trong-giao-tiếp-thời-gian-thực)
  * [3.2. Kết hợp RESTful API, Worker nền và kênh thời gian thực](#32-kết-hợp-restful-api-worker-nền-và-kênh-thời-gian-thực)
  * [3.3. WebSocket và SignalR: cơ chế truyền tải, Hub, Group và Auto-Reconnect](#33-websocket-và-signalr-cơ-chế-truyền-tải-hub-group-và-auto-reconnect)
  * [3.4. Đặc tả hợp đồng sự kiện SignalR và vận hành đa máy chủ](#34-đặc-tả-hợp-đồng-sự-kiện-signalr-và-vận-hành-đa-máy-chủ)
* [4. Bảng đối chiếu nhanh và checklist triển khai](#4-bảng-đối-chiếu-nhanh-và-checklist-triển-khai)

---

## 1. Bài 1: Tổng quan hệ thống phân tán và các mô hình trao đổi thông điệp (MEP)

### 1.1. Bản chất hệ thống phân tán và ứng dụng phân tán

* **`[Tài liệu LMS]` Khái niệm:** Theo tiếp cận của Tanenbaum và van Steen, hệ thống phân tán gồm các phần tử tính toán tự trị phối hợp qua mạng, chia sẻ tài nguyên và xuất hiện trước người dùng/bên ngoài như một hệ thống thống nhất (ẩn giấu sự phân tán bên trong).
* **`[Tài liệu LMS]` Thông điệp và kết nối liên tiến trình:** Các tiến trình tách rời không gian bộ nhớ trao đổi dữ liệu qua thông điệp, thường tách biệt phần điều khiển/định tuyến (metadata/header) và phần dữ liệu nghiệp vụ (payload).
* **`[Tài liệu LMS]` Ví dụ thực tế:** Ứng dụng gọi xe/đặt đồ ăn, sàn thương mại điện tử, hệ thống học trực tuyến (luồng nộp bài lưu tệp, ghi nhận nộp bài, gửi thông báo cho giảng viên), ứng dụng nhắn tin.
* **`[Chuyên sâu & Kiến trúc]` Lời gọi cục bộ vs. lời gọi qua mạng:**
  * Lời gọi hàm trong cùng tiến trình dùng chung bộ nhớ, thời gian thực thi cỡ nano/micro-giây và xác suất thất bại gần như bằng $0$.
  * Giao tiếp qua mạng giữa các tiến trình/máy chủ phải chịu độ trễ biến thiên, mất gói/đứt kết nối, phân mảnh dữ liệu, nhiều điểm quản trị độc lập và **lỗi một phần (*partial failure*)** — một nút có thể chết hoặc treo trong khi các nút khác vẫn hoạt động.

### 1.2. Monolithic vs. Ứng dụng phân tán

* **`[Tài liệu LMS]` Ứng dụng đơn khối (Monolithic):** Các lớp/mô-đun có thể tách biệt về mặt mã nguồn nhưng thường chạy chung tiến trình hoặc gói triển khai; gọi trực tiếp trong bộ nhớ nên nhanh, đồng bộ và ít chịu tác động trực tiếp của mạng, nhưng thay đổi nhỏ dễ kéo theo kiểm thử và triển khai lại toàn bộ.
* **`[Tài liệu LMS]` Ứng dụng phân tán:** Các thành phần phân bố qua mạng trên nhiều tiến trình, máy chủ, container hoặc vùng triển khai; bắt buộc xử lý độ trễ, lỗi kết nối, *timeout*, *retry*, định dạng dữ liệu, xác thực/bảo mật và khả năng quan sát (*observability*).
* **`[Chuyên sâu & Kiến trúc]` Sự đánh đổi kiến trúc:**
  * *Lợi ích:* Mở rộng độc lập từng thành phần, cô lập lỗi tốt hơn, linh hoạt chọn công nghệ theo bài toán.
  * *Chi phí:* Độ phức tạp giao tiếp mạng, tính nhất quán dữ liệu phân tán, truy vết lỗi đa tiến trình (*distributed tracing*) và chi phí vận hành.

### 1.3. Các mô hình trao đổi thông điệp (MEP) chuẩn

* **`[Tài liệu LMS]` Request–Response (`In-Out`):** Bên gửi phát yêu cầu và chờ phản hồi (hoặc thông báo lỗi/*fault*) từ bên nhận. Phù hợp thao tác đồng bộ/truy vấn trạng thái, nhưng dễ gây *temporal coupling* nếu thiếu *timeout*, *retry* hoặc *circuit breaker*.
* **`[Tài liệu LMS]` Fire-and-Forget / One-Way (`In-Only` và `Out-Only`):** Bên gửi truyền thông điệp một chiều mà không chờ dữ liệu trả về từ phía ứng dụng nhận. Biến thể **Robust In-Only** vẫn có thể trả về trạng thái hoặc thông báo lỗi nếu xảy ra sự cố truyền vận/xử lý.
* **`[Tài liệu LMS]` Solicit-Response (`Out-In`):** Bên cung cấp dịch vụ chủ động phát yêu cầu/truy vấn và kỳ vọng phản hồi từ phía bên kia.
* **`[Tài liệu LMS]` Publish–Subscribe và Push–Pull:** Trao đổi nhiều bên (1-nhiều) hoặc điều phối luồng tác vụ qua trung gian/socket giúp tách rời người phát (*publisher*) khỏi người nhận (*subscriber*).

### 1.4. Kiến thức chuyên sâu về giao tiếp liên tiến trình và độ tin cậy

* **`[Chuyên sâu & Kiến trúc]` Command vs. Event:**
  * *Command:* Yêu cầu hành động hướng tới đích cụ thể (ví dụ `SubmitAssignment`), có thể thành công hoặc bị từ chối về nghiệp vụ.
  * *Event:* Thông báo sự kiện đã xảy ra (ví dụ `SubmissionCreated`, `SubmissionGraded`) để các thành phần quan tâm tự phản ứng bất đồng bộ (*loose coupling*).
* **`[Chuyên sâu & Kiến trúc]` Temporal Coupling và Message Broker:** Giao tiếp đồng bộ trực tiếp buộc hai bên cùng sẵn sàng cùng lúc; dùng *message broker* (như RabbitMQ, Apache Kafka) hỗ trợ lưu bền vững, đệm tải và xử lý bất đồng bộ, nhưng thêm bước nhảy mạng và chi phí vận hành.
* **`[Chuyên sâu & Kiến trúc]` Ngữ nghĩa giao nhận và Idempotency:**
  * *At-most-once:* Không gửi lại khi mất phản hồi — có thể mất tin, không nhân bản.
  * *At-least-once:* Có *retry* khi chưa nhận xác nhận — giảm nguy cơ mất tin nhưng dễ sinh bản sao trùng lặp.
  * *Effectively-once:* Đạt được nhờ kết hợp truyền tin tin cậy với xử lý **idempotent** (thực thi 1 lần hay nhiều lần với cùng dữ liệu/khóa chống trùng lặp đều tạo ra cùng một trạng thái cuối cùng).
* **`[Chuyên sâu & Kiến trúc]` Cấu trúc thông điệp:** Tách phần điều khiển/định tuyến (mã thông điệp, mã tương quan *correlation ID*, dấu thời gian, phiên bản lược đồ) khỏi phần dữ liệu nghiệp vụ (*payload*).

### 1.5. Lát cắt đầu tiên của EduSubmit (CLI + HTTP API)

* **`[Tài liệu LMS]` Mục tiêu lát cắt đầu tiên:** Xây dựng luồng chạy thông suốt từ đầu đến cuối qua HTTP giữa máy khách dòng lệnh (CLI) và máy chủ API.
* **`[Chuyên sâu & Kiến trúc]` Phân định trách nhiệm & ranh giới giao tiếp:**
  * **CLI Client:** Phân tích tham số dòng lệnh (`studentCode`, `assignmentId`, `repositoryUrl`), đóng gói payload JSON, gắn header cần thiết và hiển thị kết quả hoặc mã lỗi rõ ràng cho người dùng.
  * **HTTP API Server:** Tiếp nhận yêu cầu qua `POST`/`GET`, kiểm tra tính hợp lệ đầu vào, thực thi xử lý tối thiểu và trả mã trạng thái HTTP chuẩn (`200`, `201`, `400`, `404`, `500`).
  * **Ranh giới giao tiếp:** Thống nhất hợp đồng JSON rõ ràng, giữ logic nghiệp vụ cốt lõi ở API (không nhồi vào CLI) và xử lý tường minh lỗi mạng/*timeout* lẫn lỗi từ máy chủ.

---

## 2. Bài 2: Xây dựng RESTful API cho tương tác máy khách–máy chủ

### 2.1. Truyền thông đồng bộ và cấu trúc thông điệp HTTP

* **`[Tài liệu LMS]` Truyền thông đồng bộ qua RESTful API:** Kế thừa mô hình yêu cầu–phản hồi từ chương 1, dùng ở ranh giới giữa máy khách và máy chủ hoặc giữa các thành phần cần giao diện đơn giản, dễ kiểm thử và dễ quan sát (*observability*). RESTful API tốt biểu diễn rõ tài nguyên nghiệp vụ, dùng đúng phương thức HTTP, trả mã trạng thái phù hợp và giữ mỗi yêu cầu tự đủ thông tin (không phụ thuộc trạng thái phiên ngầm).
* **`[Tài liệu LMS]` HTTP và tầng mạng:** HTTP là giao thức tầng ứng dụng; thông điệp HTTP khi truyền qua mạng được TCP/IP phân mảnh và đóng gói ở các tầng thấp hơn.
* **`[Tài liệu LMS]` Cấu trúc yêu cầu HTTP (3 phần):**
  1. *Dòng yêu cầu:* Phương thức (`GET`, `POST`, ...), đích yêu cầu (ví dụ `/api/assignments`) và phiên bản HTTP.
  2. *Tập phần đầu (Headers):* Siêu dữ liệu như `Content-Type`, `Accept`, token xác thực hoặc mã tương quan (*correlation ID*) để truy vết.
  3. *Phần thân (Body):* Dữ liệu nghiệp vụ (ví dụ JSON tạo lượt nộp bài), xuất hiện sau dòng trống khi có dữ liệu gửi đi.
* **`[Tài liệu LMS]` Ví dụ yêu cầu trong tài liệu:**

```http
POST /api/assignments/1/submissions HTTP/1.1
Host: localhost:5000
Content-Type: application/json
Accept: application/json

{"studentCode": "SV001", "repositoryUrl": "https://example.com/sv001/rest-api"}
```

* **`[Tài liệu LMS]` Cấu trúc phản hồi HTTP:** Gồm *dòng trạng thái* (phiên bản HTTP và mã trạng thái), *phần đầu* (siêu dữ liệu phản hồi) và *phần thân* (dữ liệu trả về).

### 2.2. Thiết kế URI, phương thức HTTP và mã trạng thái chuẩn

* **`[Chuyên sâu & Kiến trúc]` Quy tắc thiết kế URI:**
  * Dùng danh từ số nhiều biểu diễn tài nguyên theo phân cấp rõ ràng (ví dụ `/api/assignments/{assignmentId}/submissions`, `/api/submissions/{submissionId}`), tránh nhét động từ hành động vào đường dẫn.
  * Khi thao tác trên tài nguyên con, kiểm tra nhất quán quan hệ cha–con (ví dụ lượt nộp có thuộc đúng bài tập `{assignmentId}` hay không).
* **`[Chuyên sâu & Kiến trúc]` Ngữ nghĩa phương thức HTTP:**
  * `GET`: Đọc tài nguyên — an toàn (*safe*) và *idempotent*.
  * `POST`: Tạo tài nguyên mới hoặc gửi yêu cầu xử lý — thường không *idempotent* nếu không đi kèm cơ chế chống trùng lặp/*idempotency key*.
  * `PUT`: Thay thế/cập nhật toàn bộ tài nguyên theo URI chỉ định — *idempotent*.
  * `PATCH`: Cập nhật một phần tài nguyên.
  * `DELETE`: Xóa tài nguyên — *idempotent*.
* **`[Chuyên sâu & Kiến trúc]` Mã trạng thái HTTP tiêu biểu:**
  * `200 OK`: Đọc/cập nhật thành công có nội dung phản hồi.
  * `201 Created`: Tạo tài nguyên mới thành công (nên kèm header `Location` trỏ tới URI tài nguyên vừa tạo).
  * `204 No Content`: Thành công nhưng không có body trả về.
  * `400 Bad Request` / `422 Unprocessable Entity`: Dữ liệu gửi lên sai định dạng/kiểu/thiếu trường bắt buộc (`400`) hoặc đúng cấu trúc nhưng vi phạm quy tắc dữ liệu/nghiệp vụ (`422`).
  * `404 Not Found`: Không tìm thấy tài nguyên hoặc ngoài phạm vi hợp lệ.
  * `409 Conflict`: Xung đột trạng thái nghiệp vụ (ví dụ nộp bài không hợp lệ theo trạng thái hiện tại).
  * `5xx`: Lỗi phía máy chủ hoặc dịch vụ phụ thuộc.

### 2.3. DTO, ranh giới hợp đồng và tiến hóa lược đồ (Schema Evolution)

* **`[Chuyên sâu & Kiến trúc]` Phân tách DTO và Domain/Entity Model:**
  * *Request DTO:* Chỉ khai báo các trường client được phép gửi (như `studentCode`, `repositoryUrl`), tránh nhận trực tiếp thực thể cơ sở dữ liệu hoặc các trường nội bộ (như `status`, `score`, `gradedAt`) gây gán nhầm dữ liệu (*over-posting*).
  * *Response DTO:* Kiểm soát chính xác trường trả về, chuẩn hóa định dạng thời gian (ISO-8601) và ẩn chi tiết cài đặt nội bộ.
* **`[Chuyên sâu & Kiến trúc]` Tiến hóa lược đồ (Schema Evolution):** Khi cập nhật API, ưu tiên bổ sung trường tùy chọn tương thích ngược thay vì đổi tên, đổi kiểu hoặc xóa đột ngột các trường hiện hữu.

### 2.4. Stateless, Content Negotiation và Observability

* **`[Chuyên sâu & Kiến trúc]` Stateless:** Máy chủ không giữ trạng thái phiên hội thoại của client giữa các yêu cầu; mọi thông tin cần thiết (xác thực, ngữ cảnh, tham số) đi kèm từng request. Điều này giúp mở rộng theo chiều ngang (*horizontal scaling*) và cân bằng tải dễ dàng, đổi lại kích thước header tăng theo từng yêu cầu.
* **`[Chuyên sâu & Kiến trúc]` Content Negotiation & Correlation ID:** `Content-Type` xác định định dạng dữ liệu thực tế trong body, `Accept` xác định định dạng client mong muốn nhận lại; header tương quan (như `X-Request-Id` hoặc `X-Correlation-Id`) giúp lần dấu yêu cầu xuyên suốt từ CLI qua API tới các tầng xử lý.

### 2.5. Xử lý lỗi phía máy khách (CLI / HTTP Client) và đặc tả JSON

* **`[Chuyên sâu & Kiến trúc]` Phân loại và xử lý lỗi:**
  * Tách bạch **lỗi mạng / DNS / TLS / TCP hoặc *timeout*** khỏi **lỗi trạng thái HTTP `4xx` và `5xx`**.
  * Cấu hình *timeout* rõ ràng cho từng yêu cầu để tránh treo vô hạn khi máy chủ chậm hoặc nghẽn.
  * Chỉ thực hiện *retry* có giới hạn số lần (kèm *exponential backoff* và *jitter*) cho các lỗi tạm thời trên thao tác an toàn/*idempotent*, tránh *retry* mù quáng với lỗi `4xx` hoặc thao tác không *idempotent* khi chưa có cơ chế khử trùng.
* **`[Chuyên sâu & Kiến trúc]` Ví dụ Request / Response / Error JSON:**

```json
{
  "studentCode": "SV001",
  "repositoryUrl": "https://example.com/sv001/rest-api"
}
```

```json
{
  "submissionId": "SUB-1024",
  "assignmentId": 1,
  "studentCode": "SV001",
  "status": "pending",
  "submittedAt": "2026-11-29T16:00:00Z"
}
```

```json
{
  "traceId": "00-4bf92f3577b34da6a3ce929d0e0e4736-00f067aa0ba902b7-01",
  "code": "INVALID_REPOSITORY_URL",
  "message": "repositoryUrl phải là đường dẫn HTTPS hợp lệ."
}
```

---

## 3. Bài 3: Giao tiếp thời gian thực với SignalR

### 3.1. Ba mô hình MEP trong giao tiếp thời gian thực

* **`[Tài liệu LMS]` Gần thời gian thực (*near real-time*):** Giảm độ trễ giữa thời điểm sự kiện xảy ra trên máy chủ và thời điểm máy khách nhận biết mà không cần tải lại trang hoặc thăm dò định kỳ (*polling*) gây tốn tài nguyên khi trạng thái ít thay đổi.
* **`[Tài liệu LMS]` Yêu cầu–phản hồi:** Máy khách gửi một yêu cầu và nhận một phản hồi; phù hợp lấy dữ liệu, gửi thao tác ngắn, xác nhận nghiệp vụ.
* **`[Tài liệu LMS]` Đẩy dữ liệu:** Máy chủ chủ động gửi thông điệp về máy khách khi có sự kiện mới; phù hợp thông báo, cập nhật trạng thái (như `processing`, `graded`, `failed` trong **EduSubmit**), cảnh báo.
* **`[Tài liệu LMS]` Truyền luồng:** Chuỗi nhiều thông điệp được gửi theo thời gian (từ máy chủ tới máy khách, từ máy khách tới máy chủ, hoặc hai chiều), một tương tác logic không nhất thiết kết thúc bằng một phản hồi duy nhất; phù hợp tiến độ xử lý từng bước, nhật ký, dữ liệu cảm biến, luồng dữ liệu liên tục.

### 3.2. Kết hợp RESTful API, Worker nền và kênh thời gian thực

* **`[Tài liệu LMS]` Luồng kết hợp chuẩn:** Máy khách gọi REST API để tạo lượt nộp bài và nhận mã lượt nộp cùng trạng thái ban đầu; dịch vụ xử lý nền xử lý bài nộp ở phía sau, còn máy chủ đẩy trạng thái mới (`processing`, `graded`, `failed`) về máy khách qua kênh thời gian thực.
* **`[Tài liệu LMS]` Nguyên tắc nguồn sự thật:** Kênh thời gian thực **không nên là nguồn sự thật duy nhất** — sau khi mất kết nối hoặc mở lại trang, máy khách vẫn cần gọi REST API để lấy trạng thái hiện tại.
* **`[Chuyên sâu & Kiến trúc]` Tách biệt tác vụ nặng:** Đưa các bước xử lý nặng (kiểm tra mã/tệp, chấm điểm, gửi thông báo) sang dịch vụ nền/hàng đợi giúp endpoint `POST` phản hồi nhanh và ổn định.

### 3.3. WebSocket và SignalR: cơ chế truyền tải, Hub, Group và Auto-Reconnect

* **`[Tài liệu LMS]` WebSocket:** Giao thức duy trì kết nối hai chiều trên một kênh lâu dài sau bước bắt tay (*handshake*) ban đầu. Dùng WebSocket trực tiếp buộc lập trình viên tự quản lý kết nối, định dạng thông điệp, định danh máy khách, xử lý mất kết nối, kết nối lại, phân quyền theo kênh, phát rộng, gửi cho một nhóm và mở rộng khi có nhiều máy chủ.
* **`[Tài liệu LMS]` SignalR:** Thư viện của **ASP.NET Core** cung cấp **Hub** làm điểm giao tiếp giữa máy chủ và máy khách, cho phép máy chủ gọi phương thức phía máy khách, máy khách gọi phương thức trên hub, và gửi tới tất cả máy khách, một nhóm máy khách hoặc một máy khách cụ thể. SignalR không đồng nghĩa với WebSocket thuần — WebSocket là cơ chế truyền tải, còn SignalR quản lý phiên giao tiếp và định tuyến thông điệp ở tầng cao hơn.
* **`[Chuyên sâu & Kiến trúc]` Vòng đời kết nối, Group và Auto-Reconnect:**
  * SignalR thực hiện bước thương lượng (*negotiate*) và hỗ trợ các cơ chế truyền tải (như WebSocket, Server-Sent Events, Long Polling), kèm cơ chế *keep-alive* và **kết nối lại tự động** (*automatic reconnect*).
  * Nhóm (*Group*) cho phép gom các kết nối quan tâm tới cùng một phạm vi (ví dụ theo mã bài tập, mã lượt nộp hoặc người dùng) để đẩy đúng đối tượng nhận thông báo.
  * Sau khi *reconnect* thành công, cần tham gia lại *Group* (nếu cần) và gọi REST API để đồng bộ lại trạng thái hiện tại, tránh bỏ lỡ chuyển đổi trạng thái xảy ra lúc rớt kết nối.

### 3.4. Đặc tả hợp đồng sự kiện SignalR và vận hành đa máy chủ

* **`[Chuyên sâu & Kiến trúc]` Hợp đồng sự kiện (ví dụ EduSubmit):**
  * Tên sự kiện: `SubmissionStatusChanged`
  * Payload JSON mẫu:

```json
{
  "submissionId": "SUB-1024",
  "assignmentId": 1,
  "studentCode": "SV001",
  "status": "graded",
  "score": 9.5,
  "message": "Chấm điểm tự động hoàn tất.",
  "updatedAt": "2026-11-29T16:02:15Z"
}
```

* **`[Chuyên sâu & Kiến trúc]` Vận hành nhiều máy chủ và bảo mật:**
  * Khi triển khai nhiều *instance* máy chủ phía sau *reverse proxy* / *load balancer*, cần đảm bảo xác thực/ủy quyền cho kết nối thời gian thực, giữ kết nối ổn định qua proxy và sử dụng cơ chế điều phối/đồng bộ giữa các *instance* (ví dụ *backplane* như Redis) để sự kiện phát ra từ bất kỳ *instance* nào cũng tới được máy khách đang giữ kết nối.

---

## 4. Bảng đối chiếu nhanh và checklist triển khai

| Tiêu chí | Yêu cầu–phản hồi (RESTful API) | Đẩy dữ liệu (Server Push / SignalR) | Truyền luồng (Streaming) |
| :--- | :--- | :--- | :--- |
| **Chiều khởi tạo & nhịp điệu** | Client gửi request, chờ 1 response | Server chủ động đẩy khi có sự kiện | Chuỗi nhiều thông điệp theo thời gian (1 chiều hoặc 2 chiều) |
| **Tình huống điển hình** | Tạo lượt nộp, lấy danh sách/trạng thái | Thông báo `processing` / `graded` / `failed`, cảnh báo | Tiến độ xử lý từng bước, nhật ký trực tiếp, dữ liệu đo |
| **Vai trò trong EduSubmit** | Tạo tài nguyên nộp bài & đồng bộ trạng thái chuẩn | Đẩy cập nhật trạng thái ngay khi có biến động | Theo dõi chuỗi bước chấm/kiểm tra chi tiết nếu cần |

* **Checklist rà soát trước khi nghiệm thu bài thực hành:**
  * [ ] Đã tách rõ *Request DTO*, *Response DTO* và mô hình xử lý nội bộ.
  * [ ] Đã trả đúng mã trạng thái HTTP (`200`, `201` kèm `Location`, `400`, `404`, `409`, `500`) và payload lỗi rõ ràng.
  * [ ] Phía CLI đã tách lỗi mạng/*timeout* khỏi lỗi `4xx`/`5xx`.
  * [ ] Luồng thời gian thực kết hợp REST API + Worker nền + SignalR Hub/Group, có *auto-reconnect* và gọi lại REST API để đồng bộ trạng thái sau khi kết nối lại.