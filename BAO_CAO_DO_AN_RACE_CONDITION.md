<div align="center">

BỘ GIÁO DỤC VÀ ĐÀO TẠO  
**TRƯỜNG ĐẠI HỌC CÔNG NGHỆ TP. HCM**

<br/>

### ĐỒ ÁN CHUYÊN NGÀNH

<br/>

# NGHIÊN CỨU, KHAI THÁC VÀ XÂY DỰNG GIẢI PHÁP PHÒNG CHỐNG LỖ HỔNG RACE CONDITION TRÊN HỆ THỐNG WEB API GIAO DỊCH NGÂN HÀNG

<br/>

| | |
| :--- | :--- |
| Ngành: | **CÔNG NGHỆ THÔNG TIN** |
| Chuyên ngành: | **AN NINH MẠNG** |

<br/>

| | |
| :--- | :--- |
| Giảng viên hướng dẫn | : Đặng Văn Thành Nhân |
| Sinh viên thực hiện | : Hồ Thanh Sang |
| MSSV: 2380601888 | Lớp: 23DTHA6 |

<br/>

TP. Hồ Chí Minh, 2026

</div>

---

## LỜI CẢM ƠN

Để hoàn thành đồ án chuyên ngành với đề tài “Nghiên cứu, khai thác và xây dựng giải pháp phòng chống lỗ hổng Race Condition trên hệ thống Web API giao dịch ngân hàng”, bên cạnh nỗ lực tự tìm hiểu và thử nghiệm của bản thân, em đã nhận được sự hướng dẫn tận tình cùng nhiều kiến thức nền tảng từ quý Thầy, Cô Khoa Công nghệ Thông tin, Trường Đại học Công nghệ TP. HCM (HUTECH).

Em xin gửi lời cảm ơn chân thành đến Thầy Đặng Văn Thành Nhân – Giảng viên hướng dẫn đã định hướng rõ ràng về phương pháp nghiên cứu, góp ý chuyên môn đối với mô hình thực nghiệm, cơ chế kiểm soát tương tranh trong cơ sở dữ liệu cũng như cách trình bày báo cáo khoa học. Những nhận xét thẳng thắn của Thầy trong quá trình thực hiện giúp em nhận ra nhiều vấn đề kỹ thuật quan trọng mà khi lập trình thông thường dễ bỏ qua.

Em cũng xin cảm ơn gia đình và bạn bè đã luôn động viên, hỗ trợ trong suốt quá trình học tập và hoàn thiện đồ án. Do hạn chế về kinh nghiệm thực tế ở môi trường hệ thống phân tán quy mô lớn, báo cáo khó tránh khỏi những thiếu sót nhất định. Em rất mong nhận được ý kiến nhận xét, đóng góp từ quý Thầy, Cô để đề tài được hoàn thiện hơn.

Em xin chân thành cảm ơn.

---

## MỤC LỤC

- **LỜI CẢM ƠN**
- **MỤC LỤC**
- **DANH MỤC TỪ VIẾT TẮT**
- **CHƯƠNG 1: TỔNG QUAN VỀ ĐỀ TÀI**
  - 1.1. Lý do chọn đề tài
  - 1.2. Mục tiêu của đề tài
  - 1.3. Phạm vi nghiên cứu và Công cụ thực hiện
  - 1.4. Cấu trúc của báo cáo
- **CHƯƠNG 2: CƠ SỞ LÝ THUYẾT**
  - 2.1. Tổng quan về Lỗ hổng Logic nghiệp vụ
  - 2.2. Bản chất của lỗ hổng Race Condition
    - 2.2.1. Mô hình TOCTOU (Time-of-Check to Time-of-Use)
    - 2.2.2. Hiện tượng Mất mát cập nhật dữ liệu (Lost Update)
    - 2.2.3. Phân loại các kịch bản tấn công Race Condition phổ biến trên Web API
    - 2.2.4. Phân biệt Race Condition với Deadlock và Livelock
  - 2.3. Tính chất ACID và Cơ chế kiểm soát đồng thời trong Cơ sở dữ liệu
    - 2.3.1. Khóa bi quan (PCC)
    - 2.3.2. Khóa lạc quan (OCC) và RowVersion
  - 2.4. Phân tích các mức cô lập giao dịch trong SQL Server
  - 2.5. So sánh Khóa bi quan (PCC) và Khóa lạc quan (OCC)
  - 2.6. Cơ chế xử lý xung đột của Entity Framework Core Change Tracker
  - 2.7. Tổng quan các phương pháp phòng chống Race Condition trên Web API
- **CHƯƠNG 3: PHÂN TÍCH BÀI TOÁN VÀ ĐỀ XUẤT GIẢI PHÁP PHÒNG CHỐNG**
  - 3.1. Phân tích quy trình nghiệp vụ chuyển khoản nội bộ
  - 3.2. Phân tích yêu cầu hệ thống thử nghiệm
  - 3.3. Phân tích mô hình tấn công khai thác lỗ hổng trên Web API
    - 3.3.1. Mô hình hóa luồng tấn công TOCTOU trên API chuyển khoản
    - 3.3.2. Đặc tả cấu trúc giao tiếp API và Mã trạng thái phản hồi
  - 3.4. Đề xuất giải pháp phòng chống bằng Khóa lạc quan (RowVersion)
  - 3.5. Đề xuất kiến trúc phòng thủ đa tầng nâng cao (Resilient Architecture)
- **CHƯƠNG 4: THIẾT KẾ VÀ XÂY DỰNG HỆ THỐNG**
  - 4.1. Kiến trúc tổng thể và Cấu trúc dự án
    - 4.1.1. Kiến trúc phân tầng của hệ thống thực nghiệm
    - 4.1.2. Tổ chức cấu trúc thư mục mã nguồn
  - 4.2. Thiết kế cơ sở dữ liệu (`BankingPentestDB`)
    - 4.2.1. Thiết kế các bảng dữ liệu chi tiết
    - 4.2.2. Ánh xạ thực thể và cấu hình `DbContext`
  - 4.3. Xây dựng các điểm cuối dịch vụ phía Backend (ASP.NET Core Web API)
    - 4.3.1. Cài đặt điểm cuối tồn tại lỗ hổng (`/transfer-vulnerable`)
    - 4.3.2. Cài đặt điểm cuối đã vá lỗi bằng Khóa lạc quan (`/transfer`)
    - 4.3.3. Cài đặt điểm cuối tối ưu đa tầng (`/transfer-resilient`)
    - 4.3.4. Cài đặt các điểm cuối trạng thái, khôi phục và truy vấn dữ liệu
  - 4.4. Xây dựng giao diện thử nghiệm trực quan (Security Demo Dashboard)
- **CHƯƠNG 5: THỬ NGHIỆM VÀ ĐÁNH GIÁ**
  - 5.1. Môi trường và Phương pháp thử nghiệm
    - 5.1.1. Cấu hình môi trường triển khai thử nghiệm
    - 5.1.2. Quy trình thực hiện các kịch bản đối chiếu
  - 5.2. Kịch bản 1: Thử nghiệm tải mức trung bình (20 luồng đồng thời)
    - 5.2.1. Kết quả trên cổng chưa vá lỗi (`/transfer-vulnerable`)
    - 5.2.2. Kết quả trên cổng đã vá lỗi OCC (`/transfer`)
    - 5.2.3. Kết quả trên cổng tối ưu (`/transfer-resilient`)
  - 5.3. Kịch bản 2: Thử nghiệm cường độ cao (50 luồng đồng thời)
    - 5.3.1. Kết quả trên cổng lỗi (`/transfer-vulnerable`)
    - 5.3.2. Kết quả trên cổng an toàn OCC (`/transfer`)
    - 5.3.3. Kết quả trên cổng tối ưu (`/transfer-resilient`)
  - 5.4. Kịch bản 3: Kiểm định chuyên sâu chống Deadlock và Replay Attack
    - 5.4.1. Thử nghiệm chuyển tiền chéo hai chiều đồng thời (`ACC001 <-> ACC002`)
    - 5.4.2. Thử nghiệm tấn công gửi lặp gói tin với `IdempotencyKey`
  - 5.5. Tổng hợp số liệu và Đánh giá hiệu quả giải pháp
    - 5.5.1. Bảng tổng hợp đối chiếu kết quả thực nghiệm
    - 5.5.2. Đánh giá hiệu năng xử lý và độ trễ phản hồi (Latency & Throughput)
    - 5.5.3. Đánh giá ưu điểm và hạn chế của giải pháp
- **CHƯƠNG 6: KẾT LUẬN VÀ HƯỚNG PHÁT TRIỂN**
  - 6.1. Kết luận
  - 6.2. Hướng phát triển
- **TÀI LIỆU THAM KHẢO**

---

## DANH MỤC TỪ VIẾT TẮT

| Từ viết tắt | Tiếng Anh | Giải thích tiếng Việt |
| :--- | :--- | :--- |
| **ACID** | Atomicity, Consistency, Isolation, Durability | Bốn tính chất bảo đảm tính tin cậy của giao dịch cơ sở dữ liệu |
| **API** | Application Programming Interface | Giao diện lập trình ứng dụng |
| **CRUD** | Create, Read, Update, Delete | Bốn thao tác dữ liệu cơ bản |
| **CSDL / DBMS** | Database Management System | Cơ sở dữ liệu / Hệ quản trị cơ sở dữ liệu |
| **DDL / DML** | Data Definition / Manipulation Language | Ngôn ngữ định nghĩa và thao tác dữ liệu SQL |
| **DTO** | Data Transfer Object | Đối tượng truyền dữ liệu giữa Client và API |
| **EF Core** | Entity Framework Core | Thư viện ánh xạ quan hệ đối tượng trên nền tảng .NET |
| **HTTP** | Hypertext Transfer Protocol | Giao thức truyền tải siêu văn bản |
| **JSON** | JavaScript Object Notation | Định dạng trao đổi dữ liệu văn bản |
| **MVCC** | Multi-Version Concurrency Control | Cơ chế kiểm soát đồng thời đa phiên bản |
| **OCC** | Optimistic Concurrency Control | Kiểm soát đồng thời theo khóa lạc quan |
| **ORM** | Object-Relational Mapping | Kỹ thuật ánh xạ quan hệ đối tượng |
| **OWASP** | Open Worldwide Application Security Project | Tổ chức nghiên cứu an toàn ứng dụng Web |
| **PCC** | Pessimistic Concurrency Control | Kiểm soát đồng thời theo khóa bi quan |
| **PoC** | Proof of Concept | Chương trình minh chứng khai thác lỗ hổng |
| **RPS** | Requests Per Second | Số yêu cầu xử lý được trong một giây |
| **TOCTOU** | Time-of-Check to Time-of-Use | Lỗ hổng tranh chấp giữa thời điểm kiểm tra và sử dụng |

---

## CHƯƠNG 1: TỔNG QUAN VỀ ĐỀ TÀI

### 1.1. Lý do chọn đề tài

Trong các hệ thống tài chính và ngân hàng số, dịch vụ Web API thường xuyên phải tiếp nhận số lượng lớn yêu cầu xử lý đồng thời từ ứng dụng di động, trình duyệt và các cổng thanh toán đối tác. Khác với những lỗ hổng kỹ thuật phổ biến như SQL Injection hay Cross-Site Scripting vốn xuất phát từ lỗi xử lý chuỗi đầu vào và có thể được phát hiện sớm thông qua bộ lọc cú pháp, nhóm lỗ hổng logic nghiệp vụ — tiêu biểu là Race Condition — phát sinh từ sự thiếu đồng bộ giữa các luồng thực thi khi cùng truy cập vào dữ liệu dùng chung.

Khi nhiều yêu cầu rút tiền hoặc chuyển khoản hợp lệ được gửi tới máy chủ trong cùng một khoảng thời gian rất ngắn, nếu tầng ứng dụng và tầng cơ sở dữ liệu không có cơ chế kiểm soát tương tranh chặt chẽ, các luồng có thể cùng vượt qua điều kiện kiểm tra số dư trước khi giao dịch đầu tiên kịp ghi nhận thay đổi. Kẻ tấn công lợi dụng chính cơ chế này để thực hiện hành vi chi tiêu hai lần (Double Spending), làm phát sinh số dư ảo hoặc gây thất thoát tài sản mặc dù từng gói tin đơn lẻ đều hoàn toàn hợp lệ về mặt xác thực và định dạng.

Ở chiều ngược lại, việc khắc phục Race Condition một cách đơn giản bằng cách từ chối toàn bộ các giao dịch đụng độ lại làm phát sinh những bài toán kỹ thuật khác trong vận hành thực tế. Người dùng hợp lệ có thể bị từ chối giao dịch đột ngột với mã lỗi xung đột, hệ thống có nguy cơ gặp tình trạng khóa chết (Deadlock) khi phát sinh giao dịch chuyển khoản chéo hai chiều cùng lúc, hoặc trừ tiền nhiều lần nếu client gửi lại gói tin do nghẽn mạng. Vì vậy, việc nghiên cứu bài bản từ cơ chế khai thác lỗ hổng đến thiết kế kiến trúc phòng thủ đa tầng có khả năng tự phục hồi và đối soát kế toán chính xác là yêu cầu thiết thực đối với sinh viên chuyên ngành An ninh mạng.

### 1.2. Mục tiêu của đề tài

Đề tài hướng tới bốn mục tiêu chính như sau:

1. Hệ thống hóa cơ sở lý thuyết về lỗ hổng Race Condition theo mô hình TOCTOU và hiện tượng Lost Update; phân biệt rõ Race Condition với Deadlock và Livelock; làm rõ vai trò của các mức cô lập giao dịch trong SQL Server cũng như cơ chế theo dõi thực thể của Entity Framework Core.
2. Xây dựng hệ thống thực nghiệm Banking Web API trên nền tảng .NET 10 kết hợp SQL Server LocalDB, cài đặt song song ba điểm cuối chuyển tiền để đối chiếu trực tiếp gồm: cổng tồn tại lỗ hổng (`/transfer-vulnerable`), cổng phòng thủ bằng khóa lạc quan (`/transfer`) và cổng tối ưu đa tầng (`/transfer-resilient`).
3. Thiết kế và hiện thực hóa giải pháp phòng thủ hoàn chỉnh trên cổng tối ưu, kết hợp khóa lạc quan `RowVersion`, cơ chế thử lại thông minh (Smart Retry với Exponential Backoff và Random Jitter), chuẩn hóa thứ tự khóa (Canonical Lock Ordering) để chống Deadlock, khóa chống lặp yêu cầu (`IdempotencyKey`) và sổ cái bút toán kép (`LedgerEntries`) bảo đảm cân bằng kế toán bằng 0.
4. Tiến hành thực nghiệm định lượng qua nhiều mức tải đồng thời (20 luồng, 50 luồng, chuyển tiền chéo 40 luồng và gửi lặp gói tin) nhằm đánh giá chính xác sự đánh đổi giữa tính toàn vẹn dữ liệu, tỷ lệ phục hồi giao dịch, độ trễ phản hồi và thông lượng hệ thống.

### 1.3. Phạm vi nghiên cứu và Công cụ thực hiện

Về mặt phạm vi, đề tài tập trung phân tích bài toán chuyển khoản nội bộ giữa các tài khoản ngân hàng trong kiến trúc Web API đơn thể kết nối hệ quản trị cơ sở dữ liệu quan hệ SQL Server. Trọng tâm của nghiên cứu là hiện tượng tranh chấp dữ liệu tại tầng ứng dụng kết hợp ORM và tầng CSDL, kèm theo các biện pháp xử lý ở mức đơn máy chủ. Các cơ chế điều phối phân tán qua nhiều cụm dịch vụ như Distributed Lock trên Redis hay hàng đợi sự kiện bất đồng bộ được đặt trong phần hướng phát triển của báo cáo.

Hệ thống thực nghiệm được xây dựng và kiểm thử bằng các công nghệ sau:

- Ngôn ngữ lập trình C# trên nền tảng ASP.NET Core Web API (`net10.0`), thư viện Entity Framework Core `10.0.12` và Swashbuckle Swagger `10.3.0`.
- Hệ quản trị cơ sở dữ liệu Microsoft SQL Server LocalDB (`(localdb)\mssqllocaldb`) với cơ sở dữ liệu `BankingPentestDB`.
- Giao diện kiểm thử Security Demo Dashboard xây dựng bằng HTML5, CSS3 và JavaScript thuần (`wwwroot/index.html`), sử dụng `Promise.all` để phát đồng thời yêu cầu HTTP, `crypto.randomUUID()` để sinh mã bất biến giao dịch và `AbortController` để dừng khẩn cấp.
- Hai chương trình Console PoC viết bằng C# (`PoC` và `PoC_AttackClient`) cùng kịch bản PowerShell `RunspacePool` phục vụ đo đạc chính xác độ trễ trung bình, độ trễ phân vị thứ 95 và thông lượng thực tế.

### 1.4. Cấu trúc của báo cáo

Nội dung báo cáo được trình bày trong sáu chương. Chương 1 giới thiệu lý do chọn đề tài, mục tiêu và phạm vi thực hiện. Chương 2 trình bày cơ sở lý thuyết về lỗ hổng logic nghiệp vụ, Race Condition, kiểm soát tương tranh trong SQL Server và EF Core. Chương 3 phân tích bài toán chuyển khoản nội bộ, mô hình hóa luồng tấn công và đề xuất giải pháp phòng chống đa tầng. Chương 4 mô tả chi tiết thiết kế cơ sở dữ liệu, mã nguồn Backend Web API và giao diện Dashboard. Chương 5 trình bày môi trường, kịch bản, số liệu đo đạc thực tế và đánh giá hiệu quả giải pháp. Cuối cùng, Chương 6 tổng kết các kết quả đạt được và nêu hướng phát triển tiếp theo của đề tài.

---

## CHƯƠNG 2: CƠ SỞ LÝ THUYẾT

### 2.1. Tổng quan về Lỗ hổng Logic nghiệp vụ

Lỗ hổng logic nghiệp vụ (Business Logic Vulnerabilities), được xếp vào nhóm **OWASP A04:2021 – Insecure Design**, là những sai sót bắt nguồn từ quá trình thiết kế luồng xử lý và thiếu sót các ràng buộc nghiệp vụ thay vì lỗi cú pháp hay lỗi bộ nhớ. Nếu các kỹ thuật tấn công kinh điển như SQL Injection tìm cách phá vỡ cấu trúc câu lệnh truy vấn, thì tấn công vào logic nghiệp vụ lại sử dụng hoàn toàn đúng định dạng dữ liệu và quyền truy cập hợp lệ để khai thác những tình huống nằm ngoài giả định của người thiết kế.

Trong lĩnh vực tài chính, nhóm lỗ hổng này thường khó được phát hiện bởi các công cụ quét tự động do máy quét không thể tự suy diễn các bất biến nghiệp vụ, chẳng hạn như tổng số dư của các tài khoản tham gia chuyển khoản nội bộ phải được bảo toàn sau mọi giao dịch. Một lỗ hổng logic cho phép rút tiền nhiều lần trên cùng một số dư có thể gây thiệt hại trực tiếp về tài sản mà không để lại dấu hiệu bất thường nào ở lớp tường lửa ứng dụng.

### 2.2. Bản chất của lỗ hổng Race Condition

Race Condition xảy ra trong hệ thống xử lý đa luồng hoặc bất đồng bộ khi kết quả cuối cùng của chương trình phụ thuộc vào thứ tự và thời điểm thực thi tương đối giữa các luồng cùng đọc, sửa trên một vùng dữ liệu dùng chung mà thiếu cơ chế đồng bộ hóa.

#### 2.2.1. Mô hình TOCTOU (Time-of-Check to Time-of-Use)

TOCTOU là dạng thức điển hình nhất của Race Condition trên các hệ thống Web API xử lý giao dịch. Quy trình xử lý một giao dịch thường bị tách làm hai pha độc lập: pha kiểm tra điều kiện tại thời điểm $T_{\text{check}}$ (đọc số dư hiện tại và đối chiếu `Balance >= Amount`) và pha thực thi thay đổi trạng thái tại thời điểm $T_{\text{use}}$ (cập nhật trừ tiền tài khoản gửi và cộng tiền tài khoản nhận). Khoảng thời gian chênh lệch $\Delta t = T_{\text{use}} - T_{\text{check}}$ được gọi là cửa sổ tranh chấp (Race Window). Trong thực tế, khoảng thời gian này luôn tồn tại do chi phí truyền tin qua mạng, thời gian thực thi mã ứng dụng, gọi dịch vụ phụ trợ hoặc độ trễ I/O cơ sở dữ liệu.

Khi hai hoặc nhiều yêu cầu chuyển tiền đến gần như đồng thời trong cửa sổ $\Delta t$, tất cả các luồng đều đọc được cùng một giá trị số dư ban đầu trước khi bất kỳ luồng nào kịp hoàn tất bước cập nhật. Do đó, mọi luồng đều vượt qua điều kiện kiểm tra hợp lệ và đồng loạt tiến hành bước trừ tiền, dẫn đến tình trạng chi tiêu vượt quá số dư thực có.

> *[Khung chèn Hình 2.1: Sơ đồ tuần tự mô tả cửa sổ tranh chấp TOCTOU giữa hai luồng truy cập đồng thời vào Cổng lỗi]*
>
> *Hình 2.1. Mô hình tấn công TOCTOU trên API chuyển khoản không khóa đồng thời.*

#### 2.2.2. Hiện tượng Mất mát cập nhật dữ liệu (Lost Update)

Hiện tượng Lost Update thường đi kèm với TOCTOU khi lập trình viên tính toán giá trị mới trên bộ nhớ của ứng dụng rồi ghi đè trực tiếp xuống cơ sở dữ liệu bằng một giá trị tuyệt đối. Giả sử tài khoản `ACC001` có số dư ban đầu là `5.000 VNĐ`, hai luồng `T1` và `T2` cùng thực hiện chuyển `1.000 VNĐ` sang `ACC002`. Cả hai luồng đều đọc `sender.Balance = 5.000` và tự tính ra `newBalance = 4.000`. Khi `T1` ghi xuống `ACC001 = 4.000`, ngay sau đó `T2` tiếp tục ghi đè `ACC001 = 4.000`, làm biến mất hoàn toàn phép trừ của `T1`. Trong khi đó, nếu tài khoản đích `ACC002` được cập nhật theo phép cộng tương đối (`Balance = Balance + 1000`), `ACC002` sẽ nhận đủ `2.000 VNĐ`, còn `ACC001` chỉ mất `1.000 VNĐ`, tạo ra chênh lệch dương `1.000 VNĐ` trong tổng quỹ toàn hệ thống.

#### 2.2.3. Phân loại các kịch bản tấn công Race Condition phổ biến trên Web API

Trên thực tế kiểm thử bảo mật Web API, lỗ hổng Race Condition thường được khai thác theo bốn nhóm kịch bản chính:

- **Vượt ngưỡng giới hạn (Limit Overrun):** Gửi đồng thời nhiều yêu cầu để rút quá số dư, sử dụng nhiều lần mã khuyến mãi chỉ áp dụng một lượt hoặc bình chọn vượt số lần cho phép.
- **Vượt giới hạn tần suất (Rate Limit Bypass):** Tận dụng độ trễ cập nhật bộ đếm của cơ chế chống brute-force để gửi hàng loạt mã OTP hoặc mật khẩu trong cùng một tích tắc.
- **Tranh chấp đa điểm cuối (Multi-Endpoint Race):** Kết hợp gọi song song hai API khác nhau cùng tác động lên một trạng thái dùng chung, chẳng hạn vừa tiến hành thanh toán vừa thêm sản phẩm vào giỏ hàng sau bước tính tổng tiền.
- **Gửi lặp yêu cầu (Duplicate Submission / Replay Race):** Phát lại cùng một gói tin giao dịch nhiều lần song song khi hệ thống không kiểm soát khóa định danh duy nhất cho mỗi yêu cầu.

#### 2.2.4. Phân biệt Race Condition với Deadlock và Livelock

Trong quá trình thiết kế hệ thống đồng thời, Race Condition thường bị nhầm lẫn với hai hiện tượng khác là Deadlock và Livelock. Bảng 2.1 tổng hợp các điểm khác biệt cốt lõi giữa ba hiện tượng này.

*Bảng 2.1. So sánh đặc điểm kỹ thuật giữa Race Condition, Deadlock và Livelock*

| Tiêu chí | Race Condition | Deadlock (Khóa chết) | Livelock |
| :--- | :--- | :--- | :--- |
| **Nguyên nhân gốc** | Thiếu cơ chế đồng bộ hóa khi nhiều luồng cùng truy cập và sửa đổi dữ liệu chung | Hai hay nhiều giao dịch giữ khóa tài nguyên của nhau và chờ vòng tròn | Các luồng không bị khóa cứng nhưng liên tục thay đổi trạng thái/nhường nhau khiến công việc không tiến triển |
| **Trạng thái thực thi** | Các luồng vẫn chạy hoàn tất và trả kết quả bình thường | Các luồng bị treo chờ cho đến khi hệ quản trị CSDL chủ động hủy một nạn nhân (ví dụ SQL Error 1205) | Hệ thống vẫn hoạt động nhưng tiêu tốn CPU liên tục cho các lần thử lại vô ích |
| **Hệ quả chính** | Sai lệch logic nghiệp vụ, thất thoát hoặc tạo khống dữ liệu | Giao dịch bị ngắt đột ngột, phát sinh lỗi `HTTP 500` | Suy giảm nghiêm trọng thông lượng và tăng vọt độ trễ |
| **Biện pháp phòng tránh** | Khóa bi quan, khóa lạc quan (`RowVersion`), Idempotency | Chuẩn hóa thứ tự khóa tài nguyên (Canonical Lock Ordering) | Thời gian chờ tăng theo hàm mũ kèm độ trễ ngẫu nhiên (Backoff + Jitter) |

### 2.3. Tính chất ACID và Cơ chế kiểm soát đồng thời trong Cơ sở dữ liệu

Một giao dịch cơ sở dữ liệu chuẩn phải bảo đảm bốn tính chất ACID. Tính nguyên tử (Atomicity) quy định mọi thao tác trong giao dịch phải cùng thành công hoặc cùng bị hủy bỏ hoàn toàn khi có sự cố, tuyệt đối không để xảy ra trường hợp đã trừ tiền tài khoản nguồn nhưng chưa cộng tiền tài khoản đích. Tính nhất quán (Consistency) bảo đảm dữ liệu chuyển từ trạng thái hợp lệ này sang trạng thái hợp lệ khác theo đúng các ràng buộc khóa ngoại, ràng buộc miền giá trị và cân bằng kế toán. Tính cô lập (Isolation) ngăn các giao dịch đồng thời nhìn thấy trạng thái trung gian chưa hoàn tất hoặc ghi đè lên kết quả của nhau. Cuối cùng, tính bền vững (Durability) bảo đảm dữ liệu sau khi `Commit` được lưu trữ an toàn ngay cả khi hệ thống gặp sự cố mất điện hoặc khởi động lại.

Để thực thi tính cô lập dưới áp lực truy cập đồng thời, các hệ quản trị CSDL quan hệ sử dụng hai chiến lược kiểm soát tương tranh chính là khóa bi quan và khóa lạc quan.

#### 2.3.1. Khóa bi quan (PCC)

Chiến lược khóa bi quan xuất phát từ giả định rằng xung đột ghi dữ liệu xảy ra thường xuyên. Ngay tại thời điểm đọc dữ liệu chuẩn bị cho phép cập nhật, giao dịch chủ động xin cấp khóa độc quyền hoặc khóa cập nhật (chẳng hạn gợi ý `WITH (UPDLOCK, ROWLOCK)` trong SQL Server). Khi một giao dịch đang giữ khóa này, mọi giao dịch khác cố gắng đọc để sửa cùng bản ghi buộc phải chuyển sang trạng thái chờ cho đến khi giao dịch trước hoàn tất (`Commit` hoặc `Rollback`).

#### 2.3.2. Khóa lạc quan (OCC) và RowVersion

Ngược lại với PCC, khóa lạc quan giả định rằng phần lớn các giao dịch đồng thời không đụng độ nhau nên không giữ khóa trong suốt quá trình xử lý ở tầng ứng dụng. Thay vào đó, mỗi dòng dữ liệu được bổ sung một cột kiểm soát phiên bản. Trong SQL Server, kiểu dữ liệu `ROWVERSION` (tương ứng thuộc tính `[Timestamp]` trong Entity Framework Core) là một bộ đếm nhị phân 8 byte phạm vi toàn cơ sở dữ liệu, tự động tăng mỗi khi có bất kỳ lệnh `INSERT` hoặc `UPDATE` nào làm thay đổi dòng dữ liệu đó.

Cơ chế kiểm tra xung đột của OCC diễn ra hoàn toàn ở thời điểm ghi (`SaveChangesAsync`). Khi tải thực thể vào bộ nhớ, ORM lưu giữ giá trị `RowVersion` gốc. Đến bước cập nhật, câu lệnh SQL được sinh ra có dạng:

```sql
UPDATE [Accounts]
SET [Balance] = @p0
OUTPUT INSERTED.[RowVersion]
WHERE [Id] = @p1 AND [RowVersion] = @p2_originalRowVersion;
```

Nếu giữa thời điểm đọc và thời điểm ghi đã có một luồng khác cập nhật thành công bản ghi này, giá trị `RowVersion` hiện tại trong SQL Server không còn khớp với `@p2_originalRowVersion`. Lệnh `UPDATE` tác động lên `0` dòng (`RowsAffected = 0`). ORM nhận diện số dòng bị ảnh hưởng bằng `0` và ném ra ngoại lệ `DbUpdateConcurrencyException`, giúp ứng dụng phát hiện xung đột chính xác và hủy bỏ giao dịch an toàn.

### 2.4. Phân tích các mức cô lập giao dịch trong SQL Server

Chuẩn SQL quy định các mức cô lập (Transaction Isolation Levels) nhằm cân bằng giữa mức độ an toàn dữ liệu và chi phí khóa tài nguyên. Bảng 2.2 tóm tắt hành vi của năm mức cô lập phổ biến trong SQL Server đối với bài toán chuyển khoản.

*Bảng 2.2. Phân tích các mức cô lập giao dịch trong SQL Server*

| Mức cô lập | Dirty Read | Non-Repeatable Read | Phantom Read | Đánh giá áp dụng cho bài toán chuyển khoản |
| :--- | :---: | :---: | :---: | :--- |
| **Read Uncommitted** | Có | Có | Có | Đọc cả dữ liệu chưa commit từ giao dịch khác; không an toàn cho dữ liệu tài chính. |
| **Read Committed** *(Mặc định)* | Không | Có | Có | Khóa đọc (`S` lock) được giải phóng ngay sau khi câu lệnh `SELECT` kết thúc. Nếu không dùng OCC hoặc `UPDLOCK`, **vẫn bị lỗ hổng TOCTOU và Lost Update**. |
| **Repeatable Read** | Không | Không | Có | Giữ `S` lock đến hết transaction; dễ gây Deadlock khi hai luồng cùng đọc rồi cùng nâng cấp từ `S` lock lên `X` lock. |
| **Serializable** | Không | Không | Không | Khóa phạm vi bằng Range Lock, ngăn hoàn toàn tranh chấp nhưng làm giảm mạnh thông lượng và tăng tỷ lệ Deadlock. |
| **Snapshot (MVCC)** | Không | Không | Không | Dùng phiên bản dòng lưu trong `tempdb`, không chặn thao tác đọc và tự phát hiện xung đột cập nhật tương tự cơ chế OCC. |

Điểm cần lưu ý đối với sinh viên khi làm việc với SQL Server là việc mở `BeginTransactionAsync()` ở mức cô lập mặc định `Read Committed` không tự động ngăn được Race Condition. Nguyên nhân là tại mức này, khóa chia sẻ (`Shared Lock`) trên dòng tài khoản được giải phóng ngay khi truy vấn `SELECT` hoàn tất, nên hai giao dịch cùng chạy song song vẫn có thể đọc cùng một số dư cũ nếu không có ràng buộc kiểm tra `RowVersion` lúc ghi.

### 2.5. So sánh Khóa bi quan (PCC) và Khóa lạc quan (OCC)

Việc lựa chọn giữa PCC và OCC phụ thuộc trực tiếp vào đặc trưng lưu lượng và thời gian thực thi của mỗi giao dịch. Bảng 2.3 đối chiếu hai cơ chế trên năm tiêu chí kỹ thuật chính.

*Bảng 2.3. Đối chiếu Khóa bi quan (PCC) và Khóa lạc quan (OCC)*

| Tiêu chí | Khóa bi quan (PCC) | Khóa lạc quan (OCC với RowVersion) |
| :--- | :--- | :--- |
| **Nguyên lý hoạt động** | Khóa tài nguyên ngay từ lúc đọc | Không khóa lúc đọc; kiểm tra phiên bản tại thời điểm ghi |
| **Thời gian giữ khóa CSDL** | Kéo dài suốt thời gian xử lý API và chờ I/O | Rất ngắn, chỉ giữ khóa ghi trong tích tắc thực thi `UPDATE` |
| **Ảnh hưởng hiệu năng đọc** | Có thể gây nghẽn hàng đợi nếu giao dịch giữ khóa lâu | Không làm nghẽn các luồng đọc dữ liệu |
| **Nguy cơ Deadlock** | Cao hơn nếu nhiều giao dịch khóa các bản ghi theo thứ tự trái ngược | Thấp; kết hợp chuẩn hóa thứ tự khóa sẽ triệt tiêu nguy cơ chờ vòng tròn |
| **Xử lý khi có đụng độ** | Luồng sau phải chờ (blocking) hoặc timeout | Phát hiện tức thời qua exception, phù hợp kết hợp Smart Retry trên Web API |

### 2.6. Cơ chế xử lý xung đột của Entity Framework Core Change Tracker

Trong kiến trúc ASP.NET Core, `DbContext` duy trì bộ theo dõi trạng thái đối tượng (`ChangeTracker`) hoạt động theo mẫu thiết kế Identity Map. Khi một thực thể `Account` được truy vấn mà không gắn `.AsNoTracking()`, `ChangeTracker` lưu giữ thực thể đó kèm theo bản chụp giá trị gốc (`OriginalValues`), bao gồm `RowVersion`.

Một lỗi lập trình thường gặp khi cài đặt vòng lặp thử lại (Retry) trên EF Core là chỉ gọi `RollbackAsync()` mà không làm sạch `ChangeTracker`. Nếu thực thể `sender` và `receiver` vẫn còn nằm trong `ChangeTracker` với `RowVersion` cũ, mọi truy vấn `FirstOrDefaultAsync` ở vòng lặp tiếp theo sẽ nhận lại đối tượng đang lưu trong bộ nhớ đệm thay vì đọc `RowVersion` mới nhất vừa được cập nhật dưới SQL Server. Hệ quả là mọi lần thử lại tiếp theo đều tiếp tục thất bại với `DbUpdateConcurrencyException`. Ngoài ra, các thực thể `Transaction` hoặc `LedgerEntry` được đưa vào `ChangeTracker` ở trạng thái `Added` trước khi lỗi xảy ra cũng sẽ bị ghi lặp nếu không được dọn sạch.

Do đó, sau khi hủy giao dịch (`RollbackAsync`), mã nguồn bắt buộc phải tách riêng trạng thái các thực thể tài khoản (`_context.Entry(sender).State = EntityState.Detached; _context.Entry(receiver).State = EntityState.Detached;`) và gọi `_context.ChangeTracker.Clear()` để đặt bộ theo dõi về trạng thái sạch trước khi thực hiện lần thử kế tiếp.

### 2.7. Tổng quan các phương pháp phòng chống Race Condition trên Web API

Để một Web API tài chính vừa bảo toàn dữ liệu tuyệt đối, vừa duy trì được khả năng phục vụ ổn định dưới tải đồng thời cao, giải pháp kỹ thuật cần phối hợp đồng thời nhiều lớp kiểm soát:

1. **Khóa lạc quan với `RowVersion`:** Lớp phòng thủ cốt lõi tại tầng CSDL nhằm triệt tiêu hoàn toàn hiện tượng Lost Update và ghi đè số dư cũ.
2. **Thử lại thông minh (Smart Retry với Exponential Backoff và Jitter):** Thay vì từ chối người dùng ngay khi gặp xung đột đầu tiên, hệ thống chủ động thử lại có giới hạn (`maxRetries = 3`) với thời gian nghỉ tăng theo lũy thừa bậc 2 cộng độ trễ ngẫu nhiên (Jitter) nhằm phân tán thời điểm va chạm của các luồng:
   $$\text{delayMs} = \text{baseDelayMs} \times 2^{\text{attempt}} + \text{Random}(0, 25)$$
3. **Chuẩn hóa thứ tự khóa (Canonical Lock Ordering):** Khi giao dịch thao tác trên hai tài khoản trở lên, thứ tự truy vấn và cập nhật luôn được sắp xếp theo chiều tăng dần của mã tài khoản (`string.CompareOrdinal(fromAccount, toAccount) < 0`). Nhờ loại bỏ hoàn toàn khả năng hai luồng giữ khóa theo hai chiều đối nghịch, điều kiện chờ vòng tròn bị phá vỡ và Deadlock không thể phát sinh.
4. **Khóa chống lặp yêu cầu (Idempotency Key):** Mỗi yêu cầu giao dịch từ phía client mang theo một khóa định danh duy nhất được đánh chỉ mục duy nhất có điều kiện (Filtered Unique Index) trên cột `Transactions.IdempotencyKey`. Khi xảy ra tình trạng mạng chập chờn khiến client gửi lại gói tin hoặc kẻ tấn công thực hiện Replay Attack, hệ thống nhận diện khóa trùng và trả lại đúng kết quả của giao dịch ban đầu mà không thực thi trừ tiền thêm lần nào.
5. **Sổ cái bút toán kép (Double-Entry Ledger):** Thay vì chỉ lưu một dòng lịch sử giao dịch đơn lẻ, mọi giao dịch thành công đều ghi đồng thời hai bút toán đối ứng bất biến vào bảng `LedgerEntries`: một bút toán ghi nợ (`DEBIT`, giá trị âm `-Amount`) cho tài khoản gửi và một bút toán ghi có (`CREDIT`, giá trị dương `+Amount`) cho tài khoản nhận. Tổng đại số của toàn bộ cột `Amount` trên sổ cái luôn phải bằng `0` ($\sum \text{LedgerEntries.Amount} = 0$), tạo cơ sở đối soát kế toán tức thời và minh bạch.

---

## CHƯƠNG 3: PHÂN TÍCH BÀI TOÁN VÀ ĐỀ XUẤT GIẢI PHÁP PHÒNG CHỐNG

### 3.1. Phân tích quy trình nghiệp vụ chuyển khoản nội bộ

Nghiệp vụ chuyển khoản nội bộ giữa tài khoản nguồn (`SenderAccountNumber`) và tài khoản đích (`ReceiverAccountNumber`) với số tiền `Amount` phải bảo đảm tuân thủ chặt chẽ năm quy tắc bất biến sau:

1. Dữ liệu đầu vào phải hợp lệ: số tiền chuyển lớn hơn `0`, mã tài khoản gửi và nhận không được rỗng và không được trùng nhau.
2. Yêu cầu trùng lặp theo `IdempotencyKey` chỉ được phép hạch toán tối đa một lần duy nhất; các lần gửi lại cùng khóa phải nhận được kết quả phản hồi của lần xử lý hợp lệ đầu tiên.
3. Cả tài khoản gửi và tài khoản nhận đều phải tồn tại trong hệ thống, đồng thời số dư khả dụng của tài khoản gửi tại thời điểm hạch toán không được nhỏ hơn `Amount`.
4. Phép trừ tiền ở tài khoản gửi, phép cộng tiền ở tài khoản nhận, bản ghi lịch sử `Transactions` và cặp bút toán `DEBIT`/`CREDIT` trong `LedgerEntries` phải được thực thi trong cùng một đơn vị nguyên tử.
5. Tổng số dư của toàn bộ tài khoản trước và sau bất kỳ tập hợp giao dịch chuyển khoản nội bộ nào phải không đổi, và tổng giá trị cột `Amount` trên bảng `LedgerEntries` luôn bằng `0`.

### 3.2. Phân tích yêu cầu hệ thống thử nghiệm

Hệ thống thực nghiệm **Banking Web API – Race Condition Lab** được thiết kế nhằm phục vụ đồng thời hai mục đích: minh chứng tác hại thực tế của lỗ hổng Race Condition và kiểm định định lượng hiệu quả của các cơ chế phòng chống.

Về mặt chức năng, hệ thống cần cung cấp ba điểm cuối chuyển tiền chạy song song để so sánh trên cùng một bộ dữ liệu nền (`ACC001` và `ACC002`), kèm theo các điểm cuối truy vấn trạng thái số dư, giá trị `RowVersion`, dữ liệu đối soát sổ cái, lịch sử giao dịch SQL Server và chức năng đặt lại dữ liệu mẫu nhanh chóng giữa các đợt đo. Phía người dùng cần có một giao diện Dashboard trực quan hỗ trợ điều chỉnh số lượng luồng bắn đồng thời, theo dõi nhật ký kiểm toán theo thời gian thực và thống kê các chỉ số hiệu năng.

Về mặt phi chức năng và bảo mật, cổng lỗi phải tái hiện rõ ràng hiện tượng TOCTOU khi có độ trễ xử lý thực tế (`50–220ms`). Ngược lại, hai cổng an toàn phải bảo toàn tuyệt đối tổng quỹ dưới cường độ 20 đến 50 luồng đồng thời, riêng cổng tối ưu phải chứng minh được khả năng tự phục hồi giao dịch, không phát sinh lỗi `HTTP 500` do Deadlock khi chạy chuyển khoản hai chiều đồng thời và chặn triệt để các gói tin gửi lặp.

### 3.3. Phân tích mô hình tấn công khai thác lỗ hổng trên Web API

#### 3.3.1. Mô hình hóa luồng tấn công TOCTOU trên API chuyển khoản

Trong mô hình tấn công thử nghiệm, kẻ tấn công sở hữu tài khoản `ACC001` có số dư thực tế `5.000 VNĐ` và chỉ định tài khoản nhận là `ACC002` (đang có `5.000 VNĐ`). Thay vì gửi từng yêu cầu tuần tự, kẻ tấn công sử dụng chương trình đa luồng (`Task.WhenAll` trên C# hoặc `Promise.all` trên trình duyệt) để đồng loạt phát $N$ yêu cầu `POST /api/Banking/transfer-vulnerable` với cùng mức chuyển `1.000 VNĐ`.

Tại cổng `/transfer-vulnerable`, mỗi luồng xử lý thực hiện đọc không theo dõi (`.AsNoTracking()`) ở bước kiểm tra số dư, sau đó đi qua khoảng trễ xử lý ngẫu nhiên `50–220ms` trước khi thực thi lệnh SQL cập nhật trực tiếp số dư đã tính sẵn trên RAM (`newSenderBalance = sender.Balance - request.Amount`). Do toàn bộ $N$ luồng đều hoàn tất bước đọc trước khi luồng đầu tiên kịp thực thi lệnh `UPDATE`, cả $N$ luồng đều thấy `Balance = 5.000 >= 1.000`. Kết quả là tài khoản `ACC001` bị ghi đè lặp lại về giá trị `4.000 VNĐ` (hoặc giảm rất ít tùy nhịp trễ), trong khi `ACC002` được cộng dồn đủ $N \times 1.000\text{ VNĐ}$, phá vỡ tính toàn vẹn của hệ thống ngân hàng.

#### 3.3.2. Đặc tả cấu trúc giao tiếp API và Mã trạng thái phản hồi

Toàn bộ các điểm cuối dịch vụ của hệ thống được tổ chức trong `BankingController` dưới đường dẫn gốc `/api/Banking`, giao tiếp qua định dạng JSON như mô tả trong Bảng 3.1.

*Bảng 3.1. Đặc tả các điểm cuối API và mã trạng thái phản hồi của hệ thống*

| Phương thức & Đường dẫn | Vai trò nghiệp vụ | Dữ liệu đầu vào chính | Mã HTTP phản hồi |
| :--- | :--- | :--- | :--- |
| `POST /api/Banking/transfer-vulnerable` | Cổng lỗi minh chứng lỗ hổng TOCTOU / Lost Update | `senderAccountNumber`, `receiverAccountNumber`, `amount` | `200`, `400`, `404`, `499` |
| `POST /api/Banking/transfer` | Cổng phòng thủ cơ bản bằng Khóa lạc quan (`RowVersion`) | `senderAccountNumber`, `receiverAccountNumber`, `amount` | `200`, `409`, `400`, `404`, `499` |
| `POST /api/Banking/transfer-resilient` | Cổng tối ưu đa tầng (Idempotency, Canonical Lock, OCC Retry, Ledger) | `senderAccountNumber`, `receiverAccountNumber`, `amount`, `idempotencyKey?` | `200`, `409`, `400`, `404`, `499` |
| `GET /api/Banking/status` | Trả về số dư, `RowVersion`, tổng quỹ và đối soát sổ cái `LedgerEntries` | Không | `200`, `500` |
| `GET /api/Banking/accounts` | Trả về danh sách tài khoản kèm `RowVersion` dạng Base64 | Không | `200`, `500` |
| `GET /api/Banking/transactions` | Truy vấn lịch sử giao dịch gần nhất kèm thống kê trạng thái | Query `?limit=100` (giới hạn `1..500`) | `200`, `500` |
| `POST /api/Banking/reset` | Đặt lại số dư `ACC001`, `ACC002` và xóa sạch `LedgerEntries`, `Transactions` | `acc001Balance?`, `acc002Balance?` (cho phép body rỗng) | `200`, `400` |

### 3.4. Đề xuất giải pháp phòng chống bằng Khóa lạc quan (RowVersion)

Phương án phòng chống cơ bản được hiện thực hóa tại `/api/Banking/transfer` dựa trên tính năng Concurrency Token tích hợp sẵn của EF Core và SQL Server. Cột `RowVersion` trên bảng `Accounts` được khai báo bằng Data Annotation `[Timestamp]` và cấu hình `.IsRowVersion()` trong `BankingContext`. Khi xử lý chuyển tiền, hai thực thể `sender` và `receiver` được truy vấn ở chế độ Tracking trong phạm vi một Transaction tường minh (`BeginTransactionAsync`). Tại thời điểm `SaveChangesAsync`, nếu có bất kỳ luồng nào khác đã cập nhật trước một trong hai tài khoản, EF Core phát hiện `RowsAffected == 0` và ném `DbUpdateConcurrencyException`. Hệ thống lập tức gọi `RollbackAsync()`, xóa sạch `ChangeTracker`, ghi nhận bản ghi kiểm toán mang trạng thái `Conflict` và phản hồi mã `HTTP 409 Conflict` để bảo toàn tuyệt đối số dư.

### 3.5. Đề xuất kiến trúc phòng thủ đa tầng nâng cao (Resilient Architecture)

Dù giải pháp ở mục 3.4 đã ngăn chặn hoàn toàn tình trạng thất thoát tiền, việc vận hành thực tế đòi hỏi phải giải quyết thêm ba hạn chế cố hữu: tỷ lệ từ chối `409 Conflict` quá cao khi có tranh chấp nhẹ, nguy cơ Deadlock khi chuyển khoản hai chiều đồng thời và rủi ro gửi lặp gói tin (Replay Attack) cũng như thiếu sổ cái đối soát. Vì vậy, cổng `/api/Banking/transfer-resilient` được thiết kế với kiến trúc bốn lớp phối hợp khép kín:

- **Lớp 1 – Kiểm tra Idempotency trước khi giao dịch:** Tiếp nhận `IdempotencyKey` từ client, kiểm tra nhanh trong `Transactions` và kết hợp cơ chế bắt lỗi trùng chỉ mục duy nhất (`SqlException` mã `2601` hoặc `2627`) ở tầng CSDL để xử lý trường hợp hai gói tin trùng khóa lọt vào cùng một thời điểm.
- **Lớp 2 – Chuẩn hóa thứ tự khóa tài nguyên:** Sắp xếp cặp tài khoản tham gia giao dịch theo thứ tự từ điển tăng dần (`CompareOrdinal`) trước cả bước truy vấn và bước cập nhật số dư nhằm triệt tiêu khả năng chờ vòng tròn.
- **Lớp 3 – OCC kết hợp Smart Retry:** Thực hiện tối đa `3` lần thử lại (`4` lần thử tổng cộng) khi bắt `DbUpdateConcurrencyException`. Giữa các lần thử, thực thể cũ được tách khỏi `ChangeTracker` (`EntityState.Detached` và `ChangeTracker.Clear()`) trước khi nghỉ theo công thức `delayMs = 15 * 2^attempt + Random(0, 25)`.
- **Lớp 4 – Hạch toán sổ cái bút toán kép:** Trong cùng Transaction với thao tác cập nhật số dư và ghi `Transactions`, tự động sinh hai dòng đối ứng `DEBIT` (`-Amount`) và `CREDIT` (`+Amount`) vào bảng `LedgerEntries` để phục vụ đối soát tự động qua API `/status`.

---

## CHƯƠNG 4: THIẾT KẾ VÀ XÂY DỰNG HỆ THỐNG

### 4.1. Kiến trúc tổng thể và Cấu trúc dự án

#### 4.1.1. Kiến trúc phân tầng của hệ thống thực nghiệm

Hệ thống được tổ chức theo mô hình kiến trúc bốn tầng tách biệt rõ vai trò xử lý. Tầng trên cùng là tầng Client và công cụ kiểm thử gồm giao diện web Security Demo Dashboard (`wwwroot/index.html`) cùng hai ứng dụng Console PoC dùng để phát sinh đồng thời nhiều yêu cầu HTTP/JSON. Mọi yêu cầu được định tuyến vào tầng dịch vụ Backend ASP.NET Core Web API thông qua bộ điều khiển `BankingController`, nơi phân tách ba cơ chế xử lý chuyển khoản (`/transfer-vulnerable`, `/transfer`, `/transfer-resilient`) và nhóm các điểm cuối quan sát, khôi phục trạng thái (`/status`, `/accounts`, `/transactions`, `/reset`).

Bên dưới tầng dịch vụ là tầng truy cập dữ liệu sử dụng Entity Framework Core 10 thông qua lớp `BankingContext`, đảm nhiệm việc ánh xạ thực thể, theo dõi thay đổi trong `ChangeTracker` và kiểm tra xung đột `RowVersion`. Cuối cùng là tầng cơ sở dữ liệu SQL Server LocalDB (`BankingPentestDB`) lưu trữ trực tiếp các bảng `Accounts`, `Transactions`, `LedgerEntries` và `Users`.

> *[Khung chèn Hình 4.1: Sơ đồ kiến trúc phân tầng của hệ thống Banking Web API - Race Condition Lab]*
>
> *Hình 4.1. Kiến trúc phân tầng của hệ thống thực nghiệm.*

#### 4.1.2. Tổ chức cấu trúc thư mục mã nguồn

Mã nguồn toàn bộ dự án tại thư mục gốc được sắp xếp thành các mô-đun độc lập nhằm thuận tiện cho việc biên dịch và chạy thử nghiệm đối chiếu:

```text
D:\DACN - Copy\
├── PoC_AttackClient\
│   ├── PoC_AttackClient.csproj        # Ứng dụng Console PoC bắn 15 luồng vào cổng lỗi
│   └── Program.cs
└── Web API\
    ├── Web API.slnx                   # Solution Visual Studio chính
    └── Web API\
        ├── Web API.csproj             # Dự án Web API (.NET 10, EF Core 10.0.12, Swagger 10.3.0)
        ├── Program.cs                 # Cấu hình dịch vụ, Swagger, phục vụ Dashboard và AutoInit DB
        ├── appsettings.json           # Chuỗi kết nối LocalDB (BankingPentestDB)
        ├── BankingContext.cs          # DbContext ánh xạ Entity và Filtered Unique Index
        ├── seed_data.sql              # Script SQL khởi tạo dữ liệu mẫu mở rộng trên SSMS
        ├── Models\
        │   ├── User.cs                # Thực thể người dùng
        │   ├── Account.cs             # Thực thể tài khoản kèm [Timestamp] RowVersion
        │   ├── Transaction.cs         # Thực thể giao dịch kèm IdempotencyKey
        │   └── LedgerEntry.cs         # Thực thể sổ cái bút toán kép (DEBIT / CREDIT)
        ├── Controllers\
        │   └── BankingController.cs   # Chứa 7 endpoints (3 cổng transfer và 4 API hỗ trợ)
        ├── Properties\
        │   └── launchSettings.json    # Cấu hình khởi chạy HTTP (localhost:5000) / HTTPS (7074)
        ├── wwwroot\
        │   └── index.html             # Giao diện Security Demo Dashboard
        └── PoC\
            ├── PoC.csproj             # Công cụ Console kiểm định 20 luồng [1] Lỗi / [2] OCC
            └── Program.cs
```

### 4.2. Thiết kế cơ sở dữ liệu (`BankingPentestDB`)

#### 4.2.1. Thiết kế các bảng dữ liệu chi tiết

Cơ sở dữ liệu `BankingPentestDB` gồm bốn bảng chính, trong đó `Accounts`, `Transactions` và `LedgerEntries` trực tiếp tham gia vào luồng giao dịch và kiểm toán tương tranh. Thiết kế chi tiết các cột dữ liệu được trình bày trong Bảng 4.1.

*Bảng 4.1. Đặc tả lược đồ các bảng dữ liệu trong `BankingPentestDB`*

| Tên bảng | Cột dữ liệu | Kiểu dữ liệu SQL | Ràng buộc & Ý nghĩa |
| :--- | :--- | :--- | :--- |
| **Accounts** | `Id` | `INT` | `PRIMARY KEY`, `IDENTITY(1,1)` |
| | `AccountNumber` | `NVARCHAR(20)` | `NOT NULL`, `UNIQUE` (ví dụ `ACC001`, `ACC002`) |
| | `Balance` | `DECIMAL(18,2)` | `NOT NULL`, lưu số dư khả dụng |
| | `RowVersion` | `ROWVERSION` | `NOT NULL`, khóa lạc quan tự tăng mỗi khi bản ghi cập nhật |
| **Transactions** | `Id` | `INT` | `PRIMARY KEY`, `IDENTITY(1,1)` |
| | `SenderAccountNumber` | `NVARCHAR(20)` | `NOT NULL`, đánh chỉ mục tra cứu |
| | `ReceiverAccountNumber` | `NVARCHAR(20)` | `NOT NULL`, đánh chỉ mục tra cứu |
| | `Amount` | `DECIMAL(18,2)` | `NOT NULL`, giá trị chuyển khoản |
| | `Timestamp` | `DATETIME2` | `NOT NULL`, `DEFAULT GETUTCDATE()` |
| | `Status` | `NVARCHAR(20)` | `NOT NULL` (`Success`, `Failed`, `Conflict`) |
| | `Note` | `NVARCHAR(255)` | `NULL`, ghi chú chi tiết hoặc thông tin retry |
| | `IdempotencyKey` | `NVARCHAR(100)` | `NULL`, đánh Filtered Unique Index `WHERE IdempotencyKey IS NOT NULL` |
| **LedgerEntries** | `Id` | `INT` | `PRIMARY KEY`, `IDENTITY(1,1)` |
| | `TransactionId` | `INT` | `NOT NULL`, khóa ngoại tới `Transactions(Id)` (`ON DELETE CASCADE`) |
| | `AccountNumber` | `NVARCHAR(20)` | `NOT NULL`, tài khoản ghi nhận biến động |
| | `EntryType` | `NVARCHAR(10)` | `NOT NULL`, `CHECK (EntryType IN ('DEBIT', 'CREDIT'))` |
| | `Amount` | `DECIMAL(18,2)` | `NOT NULL` (`-Amount` cho `DEBIT`, `+Amount` cho `CREDIT`) |
| | `CreatedAt` | `DATETIME2` | `NOT NULL`, `DEFAULT GETUTCDATE()` |

Việc sử dụng **Filtered Unique Index** trên cột `Transactions.IdempotencyKey` có ý nghĩa kỹ thuật quan trọng: hai cổng cũ (`/transfer-vulnerable` và `/transfer`) không gửi khóa này nên giá trị cột là `NULL` ở mọi dòng, nhờ vậy không vi phạm ràng buộc duy nhất; trong khi mọi yêu cầu hợp lệ có `IdempotencyKey` khác `NULL` ở cổng `/transfer-resilient` đều được bảo đảm duy nhất ở cấp độ lưu trữ vật lý của SQL Server.

> *[Khung chèn Hình 4.2: Sơ đồ thực thể quan hệ (ERD) giữa các bảng `Accounts`, `Transactions` và `LedgerEntries`]*
>
> *Hình 4.2. Sơ đồ quan hệ dữ liệu của cơ sở dữ liệu `BankingPentestDB`.*

#### 4.2.2. Ánh xạ thực thể và cấu hình `DbContext`

Các thực thể trong thư mục `Models` được ánh xạ sang bảng SQL Server thông qua Fluent API trong phương thức `OnModelCreating` của lớp `BankingContext` (`BankingContext.cs`). Trích đoạn dưới đây thể hiện cách khai báo khóa lạc quan `IsRowVersion()`, chỉ mục duy nhất có điều kiện và quan hệ một-nhiều giữa `Transaction` và `LedgerEntry`:

```csharp
modelBuilder.Entity<Account>(entity =>
{
    entity.ToTable("Accounts");
    entity.HasKey(a => a.Id);
    entity.HasIndex(a => a.AccountNumber).IsUnique();
    entity.Property(a => a.AccountNumber).IsRequired().HasMaxLength(20);
    entity.Property(a => a.Balance).IsRequired().HasPrecision(18, 2);
    entity.Property(a => a.RowVersion).IsRowVersion();
});

modelBuilder.Entity<Transaction>(entity =>
{
    entity.ToTable("Transactions");
    entity.HasKey(t => t.Id);
    entity.Property(t => t.Status).HasConversion<string>().HasMaxLength(20);
    entity.Property(t => t.IdempotencyKey).HasMaxLength(100);
    entity.HasIndex(t => t.IdempotencyKey)
          .IsUnique()
          .HasFilter("[IdempotencyKey] IS NOT NULL");
});

modelBuilder.Entity<LedgerEntry>(entity =>
{
    entity.ToTable("LedgerEntries");
    entity.HasKey(l => l.Id);
    entity.Property(l => l.AccountNumber).IsRequired().HasMaxLength(20);
    entity.Property(l => l.EntryType).IsRequired().HasMaxLength(10);
    entity.Property(l => l.Amount).IsRequired().HasPrecision(18, 2);
    entity.Property(l => l.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
    entity.HasOne(l => l.Transaction)
          .WithMany(t => t.LedgerEntries)
          .HasForeignKey(l => l.TransactionId)
          .OnDelete(DeleteBehavior.Cascade);
});
```

Khi ứng dụng khởi chạy trong `Program.cs`, khối khởi tạo cơ sở dữ liệu tự động (`DB AutoInit`) thực thi theo hai batch T-SQL nối tiếp. Batch thứ nhất kiểm tra tạo mới các bảng, bổ sung cột `IdempotencyKey` vào bảng `Transactions` hiện hữu nếu chưa có (`COL_LENGTH('Transactions', 'IdempotencyKey') IS NULL`), tạo bảng `LedgerEntries` và chèn dữ liệu mẫu cho hai tài khoản `ACC001`, `ACC002` (mỗi tài khoản `5.000,00 VNĐ`). Batch thứ hai tách riêng lệnh tạo `IX_Transactions_IdempotencyKey`. Lý do phải tách thành hai batch độc lập là vì trình biên dịch T-SQL của SQL Server kiểm tra sự tồn tại của tên cột trên toàn bộ batch trước khi thực thi; nếu gộp lệnh `CREATE INDEX` vào cùng batch với `ALTER TABLE ... ADD IdempotencyKey`, câu lệnh sẽ báo lỗi biên dịch khi nâng cấp từ cơ sở dữ liệu cũ.

### 4.3. Xây dựng các điểm cuối dịch vụ phía Backend (ASP.NET Core Web API)

#### 4.3.1. Cài đặt điểm cuối tồn tại lỗ hổng (`/transfer-vulnerable`)

Điểm cuối `POST /api/Banking/transfer-vulnerable` được cài đặt nhằm tái hiện chính xác điều kiện phát sinh lỗ hổng TOCTOU và Lost Update. Phương thức sử dụng `.AsNoTracking()` khi đọc số dư ban đầu của `sender` và `receiver`, kiểm tra điều kiện `sender.Balance < request.Amount`, sau đó tạo độ trễ bất đồng bộ ngẫu nhiên từ `50` đến `220 ms` bằng `Task.Delay` để mở rộng cửa sổ tranh chấp tương tự môi trường mạng thực tế.

Sau khi qua độ trễ, thay vì sử dụng khóa hoặc phép trừ nguyên tử kèm điều kiện số dư tại CSDL, hàm tính trực tiếp `decimal newSenderBalance = sender.Balance - request.Amount;` từ giá trị cũ trên bộ nhớ rồi gọi `ExecuteSqlInterpolatedAsync` để ghi đè tuyệt đối số dư tài khoản gửi (`SET Balance = {newSenderBalance}`), đồng thời cộng dồn vào tài khoản nhận (`SET Balance = Balance + {request.Amount}`). Khi nhiều luồng vượt qua bước kiểm tra cùng lúc, tài khoản gửi bị ghi đè lặp lại về giá trị gần bằng số dư ban đầu trừ đi một lần chuyển, trong khi tài khoản nhận vẫn được cộng đủ số tiền của tất cả các luồng thành công.

#### 4.3.2. Cài đặt điểm cuối đã vá lỗi bằng Khóa lạc quan (`/transfer`)

Tại điểm cuối `POST /api/Banking/transfer`, các thực thể `sender` và `receiver` được truy vấn ở chế độ Tracking để EF Core ghi nhớ `RowVersion` ban đầu. Toàn bộ bước cập nhật số dư và ghi lịch sử `Transactions` được bọc trong `await using var dbTx = await _context.Database.BeginTransactionAsync();`. Khi `SaveChangesAsync()` được thực thi, SQL Server kiểm tra khớp `RowVersion` của cả hai dòng tài khoản. Nếu một luồng khác đã hoàn tất cập nhật trước đó, ngoại lệ `DbUpdateConcurrencyException` được ném ra; khối `catch` tiến hành `RollbackAsync()`, gọi `_context.ChangeTracker.Clear()`, ghi nhận bản ghi lịch sử mang trạng thái `TransactionStatus.Conflict` để phục vụ kiểm toán và trả về mã `HTTP 409 Conflict`.

#### 4.3.3. Cài đặt điểm cuối tối ưu đa tầng (`/transfer-resilient`)

Điểm cuối `POST /api/Banking/transfer-resilient` mở rộng DTO `TransferRequest` để nhận thêm trường tùy chọn `IdempotencyKey` và kết hợp ba lớp phòng thủ liên hoàn trong cùng một quy trình xử lý.

Ở bước đầu tiên, phương thức chuẩn hóa `idempotencyKey` và kiểm tra trực tiếp trong bảng `Transactions`. Nếu khóa đã tồn tại, hàm lập tức trả về `HTTP 200 OK` kèm cờ `isDuplicate = true` và thông tin giao dịch cũ mà không mở giao dịch trừ tiền. Trong trường hợp hai gói tin mang cùng `IdempotencyKey` đến song song tại cùng một thời điểm vượt qua bước kiểm tra đọc đầu tiên, lớp bảo vệ thứ hai là nhánh `catch (DbUpdateException ex) when (idempotencyKey != null && IsUniqueConstraintViolation(ex))` sẽ bắt đúng mã lỗi vi phạm chỉ mục duy nhất của SQL Server (`2601` hoặc `2627`), thực hiện `RollbackAsync()`, làm sạch `ChangeTracker`, truy vấn lại bản ghi đã được luồng kia ghi thành công và trả về kết quả `isDuplicate = true` một cách nhất quán.

Ở bước tiếp theo, để triệt tiêu nguy cơ Deadlock khi chuyển khoản chéo hai chiều, thứ tự truy vấn và cập nhật hai tài khoản được chuẩn hóa theo chiều tăng dần mã tài khoản bằng `string.CompareOrdinal(request.SenderAccountNumber, request.ReceiverAccountNumber) < 0`. Nhờ đó, dù yêu cầu là `ACC001 -> ACC002` hay `ACC002 -> ACC001`, mọi luồng đều truy cập `ACC001` trước rồi mới tới `ACC002`.

Cuối cùng, luồng cập nhật được đặt trong vòng lặp thử lại tối đa `maxRetries = 3` (tổng cộng tối đa 4 lần thử) với `baseDelayMs = 15`. Trong mỗi lần thử, phương thức mở Transaction mới, kiểm tra số dư khả dụng, cập nhật hai tài khoản, tạo đối tượng `Transaction` cùng hai bản ghi `LedgerEntry` đối ứng (`DEBIT` ghi âm `-request.Amount` cho người gửi và `CREDIT` ghi dương `+request.Amount` cho người nhận), rồi gọi `SaveChangesAsync()` và `CommitAsync()`. Đoạn mã xử lý xung đột khi bắt `DbUpdateConcurrencyException` thể hiện rõ cách giải phóng `ChangeTracker` và tính thời gian backoff ngẫu nhiên:

```csharp
catch (DbUpdateConcurrencyException)
{
    await dbTx.RollbackAsync();

    // Giải phóng thực thể khỏi ChangeTracker để lần retry đọc RowVersion mới nhất từ DB
    if (sender != null) _context.Entry(sender).State = EntityState.Detached;
    if (receiver != null) _context.Entry(receiver).State = EntityState.Detached;
    _context.ChangeTracker.Clear();

    if (attempt < maxRetries)
    {
        int delayMs = (int)(baseDelayMs * Math.Pow(2, attempt)) + Random.Shared.Next(0, 25);
        await Task.Delay(delayMs, HttpContext.RequestAborted);
        continue;
    }

    // Hết lượt retry: ghi log Conflict với IdempotencyKey = null để không khóa mã của client
    _context.Transactions.Add(new Transaction
    {
        SenderAccountNumber = request.SenderAccountNumber,
        ReceiverAccountNumber = request.ReceiverAccountNumber,
        Amount = request.Amount,
        Status = TransactionStatus.Conflict,
        IdempotencyKey = null,
        Note = $"Xung đột đồng thời sau {maxRetries} lần retry (OCC Resilient) - Giao dịch bị từ chối an toàn"
    });
    await _context.SaveChangesAsync();

    return StatusCode(StatusCodes.Status409Conflict, new
    {
        message = $"Giao dịch bị từ chối do xung đột đồng thời sau {maxRetries} lần thử lại (OCC + Backoff).",
        status = "Conflict",
        retryCount = maxRetries
    });
}
```

Một chi tiết thiết kế cần nhấn mạnh là khi giao dịch thất bại hoàn toàn sau `maxRetries` lần thử và phải ghi nhận dòng `Conflict` để kiểm toán, giá trị `IdempotencyKey` được chủ động gán `null`. Nếu giữ nguyên `IdempotencyKey` trên bản ghi thất bại đó, chỉ mục duy nhất sẽ chặn luôn các lần gửi lại hợp lệ về sau của người dùng đối với giao dịch từng bị từ chối.

#### 4.3.4. Cài đặt các điểm cuối trạng thái, khôi phục và truy vấn dữ liệu

Bên cạnh ba cổng chuyển khoản, `BankingController` cung cấp bốn điểm cuối phụ trợ phục vụ giám sát và thực nghiệm:

- `GET /api/Banking/status`: Trả về danh sách tài khoản kèm giá trị `RowVersion` mã hóa Base64, tổng quỹ `totalBalance`, tổng biến động sổ cái `ledgerBalanceSum` (`Sum` của toàn bộ `LedgerEntries.Amount`), tổng số bút toán `ledgerCount`, cờ kiểm tra cân bằng `isLedgerBalanced` và tổng số giao dịch `transactionCount`.
- `POST /api/Banking/reset`: Cho phép nhận thân yêu cầu tùy chọn (`EmptyBodyBehavior.Allow`) để đặt lại số dư `ACC001` và `ACC002` (mặc định `5.000 VNĐ` mỗi tài khoản), đồng thời thực thi `DELETE FROM LedgerEntries` trước `DELETE FROM Transactions` theo đúng thứ tự ràng buộc khóa ngoại.
- `GET /api/Banking/accounts` và `GET /api/Banking/transactions`: Cung cấp danh sách tài khoản và tối đa `100` (hoặc tối đa `500` theo query `limit`) giao dịch gần nhất kèm trường `IdempotencyKey` để đối chiếu trực tiếp từ SQL Server.

### 4.4. Xây dựng giao diện thử nghiệm trực quan (Security Demo Dashboard)

Giao diện `wwwroot/index.html` được phát triển dưới dạng trang đơn sử dụng HTML5, CSS3 và JavaScript thuần để giao tiếp trực tiếp với các API tại `http://localhost:5000`. Giao diện chia thành hai khu vực chính. Cột điều khiển bên trái hiển thị bảng số dư và `RowVersion` thời gian thực của `ACC001`, `ACC002`, hộp cảnh báo **Tổng Quỹ Toàn Hệ Thống** (tự động báo đỏ khi tổng quỹ lệch khỏi mức thiết lập ban đầu), hộp **Sổ Cái Bút Toán Kép (Ledger)** hiển thị trạng thái `Ledger Sum = 0 VNĐ - Hợp lệ`, cùng bộ tham số cấu hình số dư reset, số lượng luồng (`1–100`), số tiền và tùy chọn dừng khi hết số dư (`HTTP 400`).

Hệ thống nút bấm bên trái bao gồm năm chức năng tương ứng: khôi phục số dư và xóa lịch sử (`/reset`), kiểm thử cổng lỗi (`/transfer-vulnerable`), kiểm thử cổng an toàn OCC (`/transfer`), bắn $N$ luồng vào cổng tối ưu (`/transfer-resilient` với `crypto.randomUUID()` tạo `IdempotencyKey` riêng cho từng request), và kiểm thử chuyển tiền chéo hai chiều (`Test Chuyển Tiền Chéo ACC001 <-> ACC002`) phát đồng thời 40 yêu cầu xen kẽ gồm 20 luồng `ACC001 -> ACC002` và 20 luồng `ACC002 -> ACC001` qua `Promise.all()`.

Khu vực bên phải trình bày hai dải chỉ số: dải KPI trạng thái HTTP (`200 OK`, `409 Conflict`, `400 Bad Request`, `Lỗi khác`) và dải thông số hiệu năng gồm **Total Retries Recovered**, **Avg Latency (ms)**, **p95 Latency (ms)**, **Throughput (RPS)** cùng **Đối Soát Sổ Cái**. Phía dưới là hai tab theo dõi gồm Nhật ký kiểm toán (Terminal) tối ưu tốc độ hiển thị bằng `requestAnimationFrame` kết hợp `AbortController` để dừng phiên thử nghiệm tức thì, và tab Lịch sử SQL Server truy vấn trực tiếp bảng `Transactions`.

> *[Khung chèn Hình 4.3: Ảnh chụp giao diện Security Demo Dashboard sau khi khởi động tại `http://localhost:5000/`]*
>
> *Hình 4.3. Giao diện Security Demo Dashboard phục vụ kiểm định Race Condition.*

---

## CHƯƠNG 5: THỬ NGHIỆM VÀ ĐÁNH GIÁ

### 5.1. Môi trường và Phương pháp thử nghiệm

#### 5.1.1. Cấu hình môi trường triển khai thử nghiệm

Toàn bộ các kịch bản thử nghiệm được triển khai và đo đạc trực tiếp trên cùng một máy trạm phát triển chạy ASP.NET Core Web API kết nối SQL Server LocalDB. Thông số cấu hình chi tiết được ghi nhận trong Bảng 5.1.

*Bảng 5.1. Thông số môi trường phần cứng và phần mềm thử nghiệm*

| Thành phần | Thông số cấu hình thực tế |
| :--- | :--- |
| **Hệ điều hành** | Microsoft Windows 11 Home (64-bit, Version `10.0.26300`) |
| **Bộ vi xử lý (CPU)** | AMD Ryzen 7 H 255 w/ Radeon 780M Graphics (8 nhân, 16 luồng) |
| **Bộ nhớ RAM** | 15,31 GB |
| **Nền tảng .NET** | Target Framework `net10.0` (SDK cài đặt `11.0.101`), EF Core `10.0.12`, Swashbuckle `10.3.0` |
| **Hệ quản trị CSDL** | Microsoft SQL Server LocalDB `(localdb)\mssqllocaldb`, database `BankingPentestDB` |
| **Máy chủ Web** | Kestrel HTTP lắng nghe tại `http://localhost:5000` |
| **Công cụ đo tải** | PowerShell `RunspacePool` (đo thời gian thực từng request, tính `Avg`, `p95`, `RPS`) và Web Dashboard (`Promise.all`) |

#### 5.1.2. Quy trình thực hiện các kịch bản đối chiếu

Để bảo đảm tính khách quan khi so sánh giữa ba cơ chế (`/transfer-vulnerable`, `/transfer`, `/transfer-resilient`), mỗi lượt đo đều tuân thủ quy trình bốn bước cố định. Trước hết, kịch bản gửi yêu cầu `POST /api/Banking/reset` để xóa sạch dữ liệu cũ trong `LedgerEntries` và `Transactions`, khôi phục số dư chuẩn `ACC001 = 5.000,00 VNĐ` và `ACC002 = 5.000,00 VNĐ` (tổng quỹ ban đầu luôn là `10.000,00 VNĐ`). Tiếp theo, hệ thống chạy một lượt khởi động (warm-up) nhằm loại bỏ sai số biên dịch JIT ở lần gọi đầu tiên. Sau đó, tập hợp $N$ luồng HTTP POST được kích hoạt đồng thời vào cổng đích. Cuối cùng, kịch bản gọi `GET /api/Banking/status` để kiểm tra số dư cuối cùng của từng tài khoản, tính độ lệch tổng quỹ (`FundDiff = TotalBalance - 10.000`), kiểm tra tổng sổ cái `LedgerBalanceSum` và tổng số bút toán `LedgerCount`.

---

### 5.2. Kịch bản 1: Thử nghiệm tải mức trung bình (20 luồng đồng thời)

Kịch bản 1 mô phỏng tình huống 20 yêu cầu chuyển khoản được gửi tới cùng một thời điểm từ tài khoản `ACC001` (`5.000,00 VNĐ`) sang `ACC002` (`5.000,00 VNĐ`), với mức tiền mỗi giao dịch là `1.000 VNĐ`. Về mặt logic tài chính, tài khoản nguồn chỉ đủ điều kiện thực hiện tối đa `5` giao dịch hợp lệ.

#### 5.2.1. Kết quả trên cổng chưa vá lỗi (`/transfer-vulnerable`)

Khi phóng đồng thời 20 luồng vào `/transfer-vulnerable`, toàn bộ `20/20` yêu cầu đều nhận được phản hồi `HTTP 200 OK` trong tổng thời gian đợt bắn `1.901 ms` (độ trễ trung bình `1.780,4 ms`, `p95 = 1.820 ms`, thông lượng `10,5 req/s`). Kiểm tra trực tiếp trong SQL Server cho thấy số dư `ACC001` còn `3.000,00 VNĐ` trong khi `ACC002` tăng vọt lên `25.000,00 VNĐ`, đẩy tổng quỹ toàn hệ thống lên `28.000,00 VNĐ`.

Kết quả này minh chứng rõ nét cơ chế TOCTOU kết hợp Lost Update: do tất cả 20 luồng cùng đọc số dư cũ trong cửa sổ trễ `50–220 ms` rồi ghi đè trực tiếp số dư `ACC001` bằng giá trị tính sẵn trên bộ nhớ, chỉ có phần nhỏ lệnh trừ tiền được giữ lại sau lần ghi đè cuối cùng, còn `ACC002` nhận đủ `20.000,00 VNĐ`, làm phát sinh lượng tiền khống lên tới `+18.000,00 VNĐ`.

> *[Khung chèn Hình 5.1: Kết quả thực nghiệm 20 luồng trên cổng `/transfer-vulnerable` qua Security Demo Dashboard]*
>
> *Hình 5.1. Hiện tượng tạo khống số dư khi tấn công 20 luồng vào cổng `/transfer-vulnerable`.*

#### 5.2.2. Kết quả trên cổng đã vá lỗi OCC (`/transfer`)

Thực hiện lại cùng kịch bản 20 luồng vào `/transfer`, chỉ có `1` giao dịch được hạch toán thành công (`HTTP 200 OK`), còn `19` luồng xung đột còn lại bị EF Core phát hiện sai lệch `RowVersion` và từ chối an toàn với mã `HTTP 409 Conflict` (thời gian đợt bắn `1.785 ms`, độ trễ trung bình `1.635,7 ms`, `p95 = 1.727 ms`, thông lượng `11,2 req/s`). Trong cơ sở dữ liệu, `ACC001` giảm xuống `4.000,00 VNĐ`, `ACC002` tăng lên `6.000,00 VNĐ`, tổng quỹ giữ nguyên `10.000,00 VNĐ` với độ lệch bằng `0`.

Mặc dù toàn vẹn dữ liệu được bảo vệ tuyệt đối, kết quả cho thấy nhược điểm về mặt trải nghiệm của cơ chế OCC đơn thuần: khi 20 yêu cầu đến cùng lúc, `19/20` yêu cầu bị đánh trượt ngay lập tức dù số dư của `ACC001` vẫn còn `4.000,00 VNĐ`.

#### 5.2.3. Kết quả trên cổng tối ưu (`/transfer-resilient`)

Khi chuyển sang cổng `/transfer-resilient` (mỗi yêu cầu gắn một `IdempotencyKey` riêng biệt), hệ thống ghi nhận `5` giao dịch thành công (`HTTP 200 OK`), `11` yêu cầu bị từ chối sau khi hết 3 lần thử lại (`HTTP 409 Conflict`), `4` yêu cầu nhận `HTTP 400 Bad Request` do tài khoản nguồn đã hết số dư khả dụng và `0` lỗi hệ thống (`HTTP 500`). Đáng chú ý, trong số 5 giao dịch thành công có tới `4` yêu cầu tự phục hồi thành công sau khi va chạm nhờ `8` vòng retry với Exponential Backoff và Jitter.

Tổng thời gian hoàn tất đợt bắn là `6.039 ms`, độ trễ trung bình `5.266,4 ms`, `p95 = 6.001 ms` và thông lượng đạt `3,3 req/s`. Sau khi kết thúc, `ACC001` về `0,00 VNĐ`, `ACC002` đạt `10.000,00 VNĐ`, tổng quỹ bảo toàn `10.000,00 VNĐ` (lệch quỹ bằng `0`). Bảng `LedgerEntries` ghi nhận chính xác `10` bút toán (`5` dòng `DEBIT` và `5` dòng `CREDIT`) với tổng đại số `LedgerBalanceSum = 0,00 VNĐ`.

> *[Khung chèn Hình 5.2: Kết quả thực nghiệm 20 luồng trên cổng `/transfer-resilient` hiển thị Retries Recovered và đối soát Sổ cái]*
>
> *Hình 5.2. Kết quả tự phục hồi và cân bằng sổ cái trên cổng `/transfer-resilient` (20 luồng).*

---

### 5.3. Kịch bản 2: Thử nghiệm cường độ cao (50 luồng đồng thời)

Kịch bản 2 nâng mức tranh chấp đồng thời lên `50` luồng chuyển từ `ACC001` sang `ACC002` với cùng mức `1.000 VNĐ / request` (tổng lượng tiền yêu cầu rút gấp 10 lần số dư thật).

#### 5.3.1. Kết quả trên cổng lỗi (`/transfer-vulnerable`)

Dưới tải `50` luồng, toàn bộ `50/50` yêu cầu đều đi qua cổng lỗi với mã `HTTP 200 OK` trong `3.509 ms` (độ trễ trung bình `2.137,3 ms`, `p95 = 3.258 ms`, thông lượng `14,2 req/s`). Hậu quả trong cơ sở dữ liệu trở nên nghiêm trọng hơn nhiều so với mức 20 luồng: `ACC001` còn `1.000,00 VNĐ`, trong khi `ACC002` tăng lên `55.000,00 VNĐ`. Tổng quỹ hệ thống bị thổi phồng thành `56.000,00 VNĐ`, tương ứng mức tạo khống lên tới `+46.000,00 VNĐ`.

#### 5.3.2. Kết quả trên cổng an toàn OCC (`/transfer`)

Trên cổng `/transfer`, khóa lạc quan cho phép `3` giao dịch hoàn tất (`200 OK`) và chặn đứng `47` yêu cầu xung đột (`409 Conflict`) trong tổng thời gian `3.859 ms` (trung bình `2.595,9 ms`, `p95 = 3.617 ms`, thông lượng `13,0 req/s`). Số dư sau thực nghiệm là `ACC001 = 2.000,00 VNĐ` và `ACC002 = 8.000,00 VNĐ`, bảo toàn tổng quỹ đúng `10.000,00 VNĐ`.

#### 5.3.3. Kết quả trên cổng tối ưu (`/transfer-resilient`)

Dưới cường độ `50` luồng đồng thời vào `/transfer-resilient`, hệ thống hoàn tất trọn vẹn `5/5` giao dịch hợp lệ (`200 OK`), không còn bất kỳ yêu cầu nào bị kẹt ở `409 Conflict`, toàn bộ `45` yêu cầu còn lại đều đọc được số dư mới bằng `0` và trả đúng mã nghiệp vụ `400 Bad Request` (không đủ số dư), với `0` lỗi `500`. Trong đó có `3` yêu cầu được tự động phục hồi thông qua `3` vòng retry. Đợt thử nghiệm kết thúc sau `10.361 ms` (độ trễ trung bình `8.897,9 ms`, `p95 = 10.158 ms`, thông lượng `4,8 req/s`), đưa `ACC001` về `0,00 VNĐ`, `ACC002` lên `10.000,00 VNĐ`, tổng quỹ `10.000,00 VNĐ`, bảng `LedgerEntries` có `10` bút toán và `LedgerBalanceSum = 0,00 VNĐ`.

> *[Khung chèn Hình 5.3: Đối chiếu kết quả bắn 50 luồng đồng thời trên Security Demo Dashboard]*
>
> *Hình 5.3. Kiểm thử cường độ cao 50 luồng đồng thời bảo toàn quỹ và sổ cái.*

---

### 5.4. Kịch bản 3: Kiểm định chuyên sâu chống Deadlock và Replay Attack

#### 5.4.1. Thử nghiệm chuyển tiền chéo hai chiều đồng thời (`ACC001 <-> ACC002`)

Để kiểm chứng cơ chế Canonical Lock Ordering trong điều kiện tranh chấp hai chiều thực tế, kịch bản phát xen kẽ đồng thời `40` luồng vào `/transfer-resilient`, gồm `20` luồng `ACC001 -> ACC002` và `20` luồng `ACC002 -> ACC001`, định mức `100 VNĐ / request`. Kết quả thu được gồm `11` giao dịch thành công (`200 OK`), `29` yêu cầu nhận `409 Conflict` sau khi hết `3` lần retry, `0` lỗi `400` và đặc biệt là **`0` lỗi `HTTP 500` hay SQL Deadlock Error 1205**.

Trong `11` giao dịch thành công có `9` giao dịch đã tự phục hồi thành công qua `17` vòng retry. Đợt chạy kéo dài `11.279 ms` (`Avg Latency = 9.081,4 ms`, `p95 = 11.141 ms`, thông lượng `3,5 req/s`). Số dư cuối cùng ghi nhận `ACC001 = 4.900,00 VNĐ`, `ACC002 = 5.100,00 VNĐ`, tổng quỹ giữ nguyên `10.000,00 VNĐ` (lệch quỹ bằng `0`), bảng `LedgerEntries` có chính xác `22` bút toán đối ứng và `LedgerBalanceSum = 0,00 VNĐ`. Thực nghiệm khẳng định việc chuẩn hóa thứ tự truy vấn tài khoản đã loại bỏ hoàn toàn tình trạng khóa chết dù hai chiều chuyển tiền xung đột trực diện ở cường độ cao.

> *[Khung chèn Hình 5.4: Nhật ký kiểm toán và thông số hiệu năng khi chạy Test Chuyển Tiền Chéo 40 luồng]*
>
> *Hình 5.4. Kết quả thử nghiệm chuyển tiền chéo 2 chiều chứng minh không xảy ra Deadlock.*

#### 5.4.2. Thử nghiệm tấn công gửi lặp gói tin với `IdempotencyKey`

Kịch bản cuối cùng mô phỏng hành vi Replay Attack hoặc lỗi mạng khiến client gửi lặp cùng một yêu cầu giao dịch. Kịch bản thiết lập số dư `5.000 / 5.000`, sau đó bắn đồng thời `10` yêu cầu `ACC001 -> ACC002` trị giá `1.000 VNĐ` cùng sử dụng chung một `IdempotencyKey` duy nhất vào `/transfer-resilient`.

Kết quả thực nghiệm ghi nhận `10/10` phản hồi `HTTP 200 OK` trong tổng thời gian `1.643 ms` (`Avg = 1.215,2 ms`, `p95 = 1.627 ms`, thông lượng `6,1 req/s`). Phân tích nội dung JSON trả về và dữ liệu CSDL cho thấy chỉ có **duy nhất `1` giao dịch thực sự được hạch toán** (`isDuplicate = false`), toàn bộ **`9` yêu cầu còn lại bị chặn** và trả về kết quả cũ với cờ `isDuplicate = true` — bao gồm cả những luồng chạm ràng buộc Filtered Unique Index `IX_Transactions_IdempotencyKey` (SQL Error `2601`/`2627`) và được xử lý chuyển hướng êm đẹp về phản hồi idempotent. Trong SQL Server, `ACC001` chỉ bị trừ đúng một lần còn `4.000,00 VNĐ`, `ACC002` đạt `6.000,00 VNĐ`, bảng `LedgerEntries` chỉ sinh đúng `2` bút toán (`1` `DEBIT`, `1` `CREDIT`) với `LedgerBalanceSum = 0,00 VNĐ`.

> *[Khung chèn Hình 5.5: Bảng Lịch sử SQL Server (Transactions) sau kịch bản Replay Attack]*
>
> *Hình 5.5. Dữ liệu bảng `Transactions` xác nhận chỉ ghi nhận duy nhất một giao dịch cho cùng `IdempotencyKey`.*

---

### 5.5. Tổng hợp số liệu và Đánh giá hiệu quả giải pháp

#### 5.5.1. Bảng tổng hợp đối chiếu kết quả thực nghiệm

Toàn bộ kết quả đo đạc qua các kịch bản thử nghiệm được tổng hợp trong Bảng 5.2 để thuận tiện cho việc so sánh định lượng giữa ba phương án cài đặt.

*Bảng 5.2. Tổng hợp kết quả thực nghiệm trên các kịch bản đối chiếu*

| Kịch bản & Điểm cuối | Số luồng | 200 OK | 409 Conflict | 400 BadReq | Err 500 / Deadlock | Retries Recovered | Avg / p95 Latency (ms) | Throughput (req/s) | Lệch quỹ (VNĐ) | Ledger Sum / Bút toán |
| :--- | :---: | :---: | :---: | :---: | :---: | :---: | :---: | :---: | :---: | :---: |
| **1a.** `/transfer-vulnerable` | 20 | 20 | 0 | 0 | 0 | 0 | 1.780,4 / 1.820 | 10,5 | **+18.000** (Lỗi) | — (0) |
| **1b.** `/transfer` (OCC) | 20 | 1 | 19 | 0 | 0 | 0 | 1.635,7 / 1.727 | 11,2 | **0** | — (0) |
| **1c.** `/transfer-resilient` | 20 | 5 | 11 | 4 | 0 | 4 (8 vòng) | 5.266,4 / 6.001 | 3,3 | **0** | **0** (10) |
| **2a.** `/transfer-vulnerable` | 50 | 50 | 0 | 0 | 0 | 0 | 2.137,3 / 3.258 | 14,2 | **+46.000** (Lỗi) | — (0) |
| **2b.** `/transfer` (OCC) | 50 | 3 | 47 | 0 | 0 | 0 | 2.595,9 / 3.617 | 13,0 | **0** | — (0) |
| **2c.** `/transfer-resilient` | 50 | 5 | 0 | 45 | 0 | 3 (3 vòng) | 8.897,9 / 10.158 | 4,8 | **0** | **0** (10) |
| **3a.** Chéo 2 chiều (`/transfer-resilient`) | 40 | 11 | 29 | 0 | **0** | 9 (17 vòng) | 9.081,4 / 11.141 | 3,5 | **0** | **0** (22) |
| **3b.** Replay Attack (`/transfer-resilient`) | 10 | 10 *(9 lặp)* | 0 | 0 | 0 | — | 1.215,2 / 1.627 | 6,1 | **0** | **0** (2) |

#### 5.5.2. Đánh giá hiệu năng xử lý và độ trễ phản hồi (Latency & Throughput)

Quan sát cột độ trễ và thông lượng trong Bảng 5.2 cho thấy một sự đánh đổi rõ rệt nhưng hoàn toàn hợp lý về mặt kỹ thuật hệ thống. Cổng `/transfer-vulnerable` đạt thông lượng cao nhất (`10,5–14,2 req/s`) nhưng không có giá trị sử dụng thực tế vì làm sai lệch nghiêm trọng dữ liệu tài chính (`+18.000 VNĐ` đến `+46.000 VNĐ`). Cổng `/transfer` với OCC thuần túy giữ được tốc độ phản hồi nhanh tương đương (`Avg = 1.635,7–2.595,9 ms`, `Throughput = 11,2–13,0 req/s`) nhờ từ chối tức thời các luồng va chạm mà không cần chờ thử lại.

Ở cổng `/transfer-resilient`, do kịch bản thực nghiệm cố ý dồn toàn bộ `20` đến `50` luồng vào tranh chấp trên cùng một tài khoản nóng (`ACC001`) trong cùng một tích tắc, phần lớn các luồng va chạm phải đi qua nhiều vòng Exponential Backoff và Jitter. Hệ quả là độ trễ trung bình tăng lên mức `5.266,4–9.081,4 ms` (`p95 = 6.001–11.141 ms`) và thông lượng giảm còn `3,3–4,8 req/s`. Đổi lại, tỷ lệ giao dịch hợp lệ được phục hồi tăng gấp `1,7` đến `5` lần (giải ngân trọn vẹn `5/5` giao dịch hợp lệ trong cả kịch bản 20 lẫn 50 luồng), đồng thời triệt tiêu Deadlock, chống Replay Attack và bảo đảm cân bằng sổ cái kép `0 VNĐ`. Trong kịch bản lưu lượng thực tế khi các giao dịch phân bổ trên nhiều tài khoản khác nhau, hầu hết yêu cầu hoàn tất ngay ở lần thử đầu tiên (`attempt = 0`) nên không chịu độ trễ từ vòng backoff.

#### 5.5.3. Đánh giá ưu điểm và hạn chế của giải pháp

Ưu điểm nổi bật của giải pháp đề xuất là tính phòng thủ theo chiều sâu và đồng bộ giữa các tầng. Việc kết hợp khóa lạc quan `RowVersion`, làm sạch `ChangeTracker`, chuẩn hóa thứ tự khóa, chỉ mục duy nhất có điều kiện cho `IdempotencyKey` và sổ cái bút toán kép `LedgerEntries` tạo ra một cơ chế khép kín từ lớp tiếp nhận API tới lớp lưu trữ SQL Server. Hơn nữa, việc ghi lại cả lịch sử `Conflict` và chi tiết `DEBIT`/`CREDIT` giúp đội ngũ vận hành và kiểm toán dễ dàng truy vết khi có dấu hiệu bất thường.

Tuy vậy, giải pháp vẫn tồn tại hai hạn chế cần lưu ý khi triển khai thực tế ở quy mô lớn. Thứ nhất, cơ chế `RowVersion` dựa trên trạng thái cục bộ của một máy chủ cơ sở dữ liệu đơn lẻ, nên chưa giải quyết được bài toán đồng bộ trên nhiều cụm dịch vụ hoặc nhiều phân vùng CSDL phân tán. Thứ hai, khi một tài khoản đơn lẻ phải hứng chịu mật độ ghi đồng thời cực lớn vượt quá ngưỡng `maxRetries = 3`, một bộ phận yêu cầu vẫn sẽ kết thúc bằng `409 Conflict` nếu không có cơ chế xếp hàng đợi tuần tự ở tầng trung gian.

---

## CHƯƠNG 6: KẾT LUẬN VÀ HƯỚNG PHÁT TRIỂN

### 6.1. Kết luận

Qua quá trình nghiên cứu lý thuyết và xây dựng hệ thống thực nghiệm, đồ án đã hoàn thành toàn bộ các mục tiêu đề ra ban đầu. Báo cáo đã làm rõ bản chất lỗ hổng Race Condition theo mô hình TOCTOU và Lost Update, chỉ ra lý do mức cô lập mặc định `Read Committed` của SQL Server không đủ sức ngăn chặn tranh chấp nếu thiếu khóa cập nhật hoặc khóa phiên bản, đồng thời phân tích cặn kẽ lỗi giữ thực thể cũ của EF Core `ChangeTracker` khi thực hiện thử lại giao dịch.

Về mặt sản phẩm kỹ thuật, hệ thống **Banking Web API – Race Condition Lab** cùng giao diện **Security Demo Dashboard** và các công cụ PoC đã vận hành ổn định, tái hiện trực quan sự khác biệt giữa cổng lỗi (`/transfer-vulnerable`), cổng phòng thủ cơ bản (`/transfer`) và cổng tối ưu đa tầng (`/transfer-resilient`). Các kết quả thực nghiệm định lượng khẳng định giải pháp phòng thủ bảo toàn `100%` tổng quỹ hệ thống và cân bằng sổ cái `0 VNĐ` qua mọi mức tải thử nghiệm (`20` và `50` luồng), đạt `0` lỗi Deadlock trên `40` luồng chuyển tiền chéo hai chiều và chặn triệt để `9/9` yêu cầu lặp lại trong kịch bản Replay Attack.

### 6.2. Hướng phát triển

Để đáp ứng yêu cầu mở rộng cho hệ thống ngân hàng lõi hoặc kiến trúc Microservices có lưu lượng lớn hơn trong tương lai, đề tài có thể được phát triển tiếp theo ba hướng chính sau:

1. **Áp dụng khóa phân tán (Distributed Lock):** Tích hợp thuật toán **Redlock** trên cụm Redis hoặc **etcd** nhằm đồng bộ hóa tài nguyên khi triển khai nhiều thực thể Web API chạy song song phía sau bộ cân bằng tải.
2. **Tuần tự hóa tài khoản nóng qua hàng đợi thông điệp:** Sử dụng **Apache Kafka** hoặc **RabbitMQ** kết hợp cơ chế phân vùng theo mã tài khoản (Partitioning by AccountNumber) để xử lý tuần tự các giao dịch trên cùng một tài khoản nóng mà vẫn duy trì thông lượng cao và không gây va chạm `RowVersion`.
3. **Hoàn thiện lớp bảo mật biên và giám sát:** Bổ sung xác thực **JWT**, giới hạn tần suất truy cập (**Rate Limiting**) theo từng người dùng/IP và tích hợp **OpenTelemetry** để theo dõi độ trễ truy vấn SQL theo thời gian thực.

---

## TÀI LIỆU THAM KHẢO

1. **OWASP Foundation**, *OWASP Top 10:2021 – A04 Insecure Design & Web Security Testing Guide: Testing for Race Conditions*, https://owasp.org.
2. **PortSwigger Web Security Academy**, *Race Conditions – Limit Overrun, Multi-Endpoint and Single-Packet Attacks*, https://portswigger.net/web-security/race-conditions.
3. **Microsoft Learn**, *Handling Concurrency Conflicts in Entity Framework Core*, https://learn.microsoft.com/en-us/ef/core/saving/concurrency.
4. **Microsoft Learn**, *Transaction Locking and Row Versioning Guide – SQL Server*, https://learn.microsoft.com/en-us/sql/relational-databases/sql-server-transaction-locking-and-row-versioning-guide.
5. **Martin Kleppmann**, *Designing Data-Intensive Applications*, O'Reilly Media, 2017 (Chapter 7: Transactions).
6. **Stripe Engineering**, *Designing Robust and Predictable APIs with Idempotency*, https://stripe.com/blog/idempotency.
