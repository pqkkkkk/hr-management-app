# Hướng dẫn Chạy Ứng dụng HR Management System

Tài liệu này hướng dẫn chi tiết cách cài đặt và chạy ứng dụng HR Management System. Hệ thống bao gồm 3 thành phần chính:
1.  **Frontend**: ReactJS
2.  **Backend 1**: Spring Boot (Java)
3.  **Backend 2**: .NET Core (C#)
4.  **Database**: PostgreSQL

---

## 1. Yêu cầu hệ thống (Prerequisites)

### 1.1. Cách chạy đơn giản nhất (Recommended)
Nếu bạn chỉ muốn chạy ứng dụng mà không cần cài đặt môi trường phát triển, bạn chỉ cần:
-   [Docker Desktop](https://www.docker.com/products/docker-desktop/)

### 1.2. Cách chạy thủ công (Development)
Nếu bạn muốn chạy từng dịch vụ riêng lẻ để phát triển, bạn cần cài đặt:
-   **Database**: PostgreSQL 13+ (hoặc chạy qua Docker)
-   **Frontend**: Node.js 18+ (khuyên dùng Node 20 LTS)
-   **Backend Spring**: JDK 17
-   **Backend .NET**: .NET SDK 9.0

---

## 2. Chạy ứng dụng
### 2.1. Chạy ứng dụng bằng Docker (Khuyên dùng)

Đây là cách nhanh nhất để khởi động toàn bộ hệ thống.

1.  Mở terminal tại thư mục gốc của dự án (nơi có file `docker-compose.yml`).
2.  Tạo file `gcs-credentials.json` (Google Cloud Storage credentials), và đặt tại đường dẫn, xem chi tiết cách lấy tại [đây](https://developers.google.com/workspace/guides/create-credentials):
    `./hr-management-server-spring/src/main/resources/gcs-credentials.json`
    *(Lưu ý: Nếu không có file này, server báo lỗi tùy cấu hình).*
3.  Chạy lệnh sau:

    ```bash
    docker-compose up --build
    ```

4.  Đợi cho đến khi các services khởi động hoàn tất. Truy cập ứng dụng tại:
    -   **Web Client (Frontend)**: [http://localhost:3000](http://localhost:3000)
    -   **Spring Server API**: [http://localhost:8080](http://localhost:8080)
    -   **Service .NET API**: [http://localhost:5177](http://localhost:5177)
    -   **PostgreSQL**: Port `5432` (User: `postgres`, Password: `pqkiet854A@`, Database: `hr_management_db`)

---

## 2.2. Chạy ứng dụng thủ công (Local Development)

Nếu bạn muốn chạy từng service riêng biệt:

### 2.2.1. Khởi tạo Database
Bạn có thể cài PostgreSQL cài máy, hoặc đơn giản là chạy container Postgres từ file docker-compose:

```bash
docker-compose up -d postgres
```
Database sẽ chạy ở port `5432`.

### 2.2.2. Chạy Spring Boot Server
1.  Mở terminal, đi vào thư mục server:
    ```bash
    cd hr-management-server-spring
    ```
2.  Cấp quyền thực thi cho file mvnw (nếu cần, trên Linux/Mac):
    ```bash
    chmod +x mvnw
    ```
3.  Chạy ứng dụng:
    ```bash
    ./mvnw spring-boot:run
    ```
    (Trên Windows dùng `mvnw.cmd spring-boot:run` hoặc mở bằng IntelliJ IDEA/Eclipse).

### 2.2.3. Chạy .NET Server
1.  Mở terminal, đi vào thư mục server:
    ```bash
    cd hr-management-server-dotnet
    ```
2.  Restore dependencies và chạy:
    ```bash
    dotnet restore
    dotnet run
    ```

### 2.2.4. Chạy Frontend Client
1.  Mở terminal, đi vào thư mục client:
    ```bash
    cd hr-management-client
    ```
2.  Cài đặt dependencies:
    ```bash
    npm install
    ```
3.  Khởi chạy:
    ```bash
    npm start
    ```
    Ứng dụng sẽ mở tại [http://localhost:3000](http://localhost:3000).

---
## 3. Truy cập ứng dụng
Đăng nhập ứng dụng với tài khoản và mật khẩu như sau
- Vai trò nhân viên:
    - Email: hoangvanem@company.com
    - Password: password123
- Vai trò manager:
    - Email: tranthibinh@company.com
    - Password: password123
- Vai trò admin:
    - Email: buivangiang@company.com
    - Password: password123
## 4. Troubleshooting
-   **Cổng bị chiếm dụng (Port Conflict)**: Đảm bảo các cổng `3000`, `8080`, `5177`, `5432` chưa được sử dụng bởi ứng dụng khác.
-   **Lỗi kết nối DB**: Kiểm tra xem container Postgres đã `healthy` chưa nếu chạy bằng Docker.
-   **Lỗi thiếu Credentials**: Kiểm tra log của Spring Boot server xem có báo lỗi thiếu file `gcs-credentials.json` không.
