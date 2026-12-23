using System.Text;
using System.Text.Json;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

const string QueueName = "workshop.materials";

var factory = new ConnectionFactory { HostName = "localhost" };
await using var connection = await factory.CreateConnectionAsync();
await using var channel = await connection.CreateChannelAsync();

// Yêu cầu 7: Khai báo queue tại Worker để chạy được trước khi Server khởi động
await channel.QueueDeclareAsync(
    queue: QueueName,
    durable: true,
    exclusive: false,
    autoDelete: false,
    arguments: null);

var consumer = new AsyncEventingBasicConsumer(channel);
consumer.ReceivedAsync += async (model, ea) =>
{
    var message = Encoding.UTF8.GetString(ea.Body.ToArray());

    try
    {
        var voucher = JsonSerializer.Deserialize<MaterialVoucher>(
            message,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        if (voucher is null || string.IsNullOrWhiteSpace(voucher.VoucherId))
        {
            throw new JsonException("Dữ liệu phiếu không hợp lệ.");
        }

        // Yêu cầu 8: Ghi 1 dòng ra console
        Console.WriteLine($"[NHẬN PHIẾU] Mã phiếu: {voucher.VoucherId} | Mã mặt hàng: {voucher.ItemCode} | Số lượng: {voucher.Quantity}");

        // Yêu cầu 10: Chỉ gửi ack sau khi ghi xong
        await channel.BasicAckAsync(deliveryTag: ea.DeliveryTag, multiple: false);
    }
    catch (JsonException ex)
    {
        Console.WriteLine($"[LỖI JSON] Bỏ qua thông điệp sai cú pháp: {ex.Message} | Raw: {message}");
        // Yêu cầu 10: Từ chối thông điệp với requeue = false
        await channel.BasicNackAsync(deliveryTag: ea.DeliveryTag, multiple: false, requeue: false);
    }
    catch (Exception ex)
    {
        Console.WriteLine($"[LỖI XỬ LÝ] {ex.Message}");
        await channel.BasicNackAsync(deliveryTag: ea.DeliveryTag, multiple: false, requeue: false);
    }
};

// Yêu cầu 10: autoAck: false
await channel.BasicConsumeAsync(
    queue: QueueName,
    autoAck: false,
    consumer: consumer);

Console.WriteLine($"Worker đang lắng nghe hàng đợi '{QueueName}'. Nhấn Enter để thoát...");
Console.ReadLine();

public record MaterialVoucher(string VoucherId, string ItemCode, int Quantity);
