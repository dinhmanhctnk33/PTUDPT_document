# Hướng dẫn chạy - Cấp vật tư cho xưởng

## 1. Khởi động RabbitMQ (Docker)

```bash
docker run -d --name rabbitmq -p 5672:5672 -p 15672:15672 rabbitmq:3-management
```

*(Nếu container đã có sẵn: `docker start rabbitmq`)*

Kiểm tra RabbitMQ đã sẵn sàng:

```bash
docker logs rabbitmq --tail 10
```

*(Đợi đến khi thấy dòng `Server startup complete`)*

## 2. Build solution

Mở terminal tại thư mục gốc chứa file `WorkshopMaterials.slnx`:

```bash
dotnet restore WorkshopMaterials.slnx
dotnet build WorkshopMaterials.slnx --no-restore
```

## 3. Chạy các ứng dụng (3 cửa sổ Terminal riêng)

**Terminal 1 — Worker:**

```bash
dotnet run --project Worker
```

**Terminal 2 — Server:**

```bash
dotnet run --project Server
```

**Terminal 3 — Client:**

```bash
dotnet run --project Client -- "VT-001" 10
```

## 4. Test nhanh các trường hợp lỗi

* **Mã mặt hàng rỗng:** `dotnet run --project Client -- "   " 5`
* **Số lượng < 1:** `dotnet run --project Client -- "VT-001" 0`