Bước 1: Execute Final.sql để khởi tạo database (tên db: cakeshopNew).

Bước 2: Mở Web.config, chỉnh sửa lại ConnectionStrings cho phù hợp.

Bước 3: Mở Package Manager Console, Execute: Update-Package Microsoft.CodeDom.Providers.DotNetCompilerPlatform -r.

Bước 4: Vào Postman, method: Post, url: https://localhost:44357/api/v1/voucher/batch/

Bước 5: Chạy Project HPCakes.
