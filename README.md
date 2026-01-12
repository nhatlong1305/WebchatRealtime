\# WebchatRealtime

\# Ứng dụng Web Chat Realtime (SignalR, ASP.NET Core)



Đây là ứng dụng web chat realtime được xây dựng theo mô hình tương tự Zalo/Messenger, sử dụng ASP.NET Core và SignalR.  

Hệ thống hỗ trợ xác thực bằng JWT, nhắn tin thời gian thực, quản lý cuộc trò chuyện và tải lịch sử tin nhắn từ cơ sở dữ liệu.



---



\## 🎯 Mục tiêu dự án



\- Xây dựng hệ thống chat realtime trên nền tảng web

\- Áp dụng SignalR để xử lý giao tiếp thời gian thực

\- Tích hợp xác thực và phân quyền bằng JWT

\- Thiết kế kiến trúc backend – frontend rõ ràng, dễ mở rộng

\- Phục vụ mục đích học tập, đồ án và portfolio cá nhân



---



\## 🚀 Chức năng chính



\- Nhắn tin thời gian thực bằng SignalR

\- Xác thực người dùng bằng JWT (Login / Authorization)

\- Chat theo cuộc trò chuyện (Conversation-based chat)

\- Kiểm soát quyền tham gia cuộc trò chuyện

\- Tải lịch sử tin nhắn khi mở cuộc trò chuyện

\- Giao diện chat theo phong cách Zalo (sidebar, bubble chat)

\- Xử lý trạng thái kết nối, join conversation ngầm



---



\## 🛠️ Công nghệ sử dụng



\### Backend

\- ASP.NET Core MVC / Web API

\- SignalR

\- Entity Framework Core

\- SQL Server

\- JWT Authentication \& Authorization



\### Frontend

\- HTML5

\- CSS3 (UI giống Zalo)

\- JavaScript

\- SignalR Client



---



\## 🏗️ Kiến trúc hệ thống



Trình duyệt

│

│ REST API (JWT)

▼

ASP.NET Core Web API

│

│ Realtime

▼

SignalR Hub (ChatHub)

│

▼

SQL Server

(Users, Conversations, ConversationMembers, Messages)



---



\## 📂 Cấu trúc thư mục



WebChat

├── Controllers

│ ├── AuthController.cs

│ ├── MessagesController.cs

├── Hubs

│ └── ChatHub.cs

├── Models

│ ├── User.cs

│ ├── Message.cs

│ ├── Conversation.cs

│ └── ConversationMember.cs

├── Views

│ └── Home

│ └── Chat.cshtml

├── wwwroot

│ ├── css

│ │ └── chat.css

│ └── js

│ └── chat.js

├── Program.cs

└── appsettings.json

WebChat

├── Controllers

│ ├── AuthController.cs

│ ├── MessagesController.cs

├── Hubs

│ └── ChatHub.cs

├── Models

│ ├── User.cs

│ ├── Message.cs

│ ├── Conversation.cs

│ └── ConversationMember.cs

├── Views

│ └── Home

│ └── Chat.cshtml

├── wwwroot

│ ├── css

│ │ └── chat.css

│ └── js

│ └── chat.js

├── Program.cs

└── appsettings.json

Bước 2: Cấu hình database



Sửa file appsettings.json:



"ConnectionStrings": {

&nbsp; "Default": "Server=.;Database=WebChatDb;Trusted\_Connection=True;"

}

Bước 3: Chạy migration

Update-Database



Bước 4: Chạy ứng dụng

dotnet run



Bước 5: Truy cập trình duyệt

https://localhost:xxxx/Home/Chat



🧪 Hướng dẫn test chat



Đăng ký và đăng nhập 2 tài khoản



Lấy JWT token từ API login



Mở 2 trình duyệt (hoặc 1 trình duyệt + Incognito)



Lưu token vào mỗi trình duyệt:



localStorage.setItem("token", "JWT\_TOKEN\_CUA\_USER");





Chọn cùng một cuộc trò chuyện



Gửi tin nhắn và kiểm tra realtime



🎓 Kết quả đạt được



Hiểu và áp dụng SignalR cho ứng dụng realtime



Làm việc với JWT trong cả REST API và SignalR



Thiết kế hệ thống chat theo mô hình conversation



Phân tách rõ ràng giữa backend và frontend



Hoàn thiện một dự án có tính thực tế cao



🚀 Hướng phát triển thêm



Hiển thị trạng thái online / offline



Typing indicator (đang gõ)



Đếm tin nhắn chưa đọc



Gửi hình ảnh và file



Responsive cho mobile



👤 Tác giả



Nguyễn Nhật Long

Sinh viên Công nghệ Thông tin

Email: longnhatnguyen.nnl@gmail.com



GitHub: https://github.com/nhatlong1305



