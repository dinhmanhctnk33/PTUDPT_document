using System.Text;
using System.Text.Json;
using Grpc.Core;
using RabbitMQ.Client;
using WorkshopMaterials;

namespace Server;

public class MaterialGrpcService : MaterialService.MaterialServiceBase
{
    private const string QueueName = "workshop.materials";

    public override async Task<IssueMaterialsReply> IssueMaterials(
        IssueMaterialsRequest request,
        ServerCallContext context)
    {
        // Yêu cầu 4: Kiểm tra dữ liệu đầu vào trước khi gửi thông điệp
        if (string.IsNullOrWhiteSpace(request.ItemCode))
        {
            throw new RpcException(new Status(
                StatusCode.InvalidArgument,
                "Mã mặt hàng không được để trống hoặc chỉ chứa khoảng trắng."));
        }

        if (request.Quantity < 1)
        {
            throw new RpcException(new Status(
                StatusCode.InvalidArgument,
                "Số lượng phải lớn hơn hoặc bằng 1."));
        }

        // Yêu cầu 5: Sinh mã phiếu và tạo payload JSON
        var voucherId = $"PM-{Guid.NewGuid().ToString("N")[..8].ToUpperInvariant()}";
        var payload = new
        {
            voucherId,
            itemCode = request.ItemCode.Trim(),
            quantity = request.Quantity
        };
        var body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(payload));

        // Yêu cầu 6: Khai báo queue workshop.materials và publish qua default exchange
        var factory = new ConnectionFactory { HostName = "localhost" };
        await using var connection = await factory.CreateConnectionAsync();
        await using var channel = await connection.CreateChannelAsync();

        await channel.QueueDeclareAsync(
            queue: QueueName,
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: null);

        var props = new BasicProperties
        {
            ContentType = "application/json",
            Persistent = true
        };

        await channel.BasicPublishAsync(
            exchange: string.Empty, // default exchange
            routingKey: QueueName,
            mandatory: false,
            basicProperties: props,
            body: body);

        // Chỉ trả phản hồi sau khi BasicPublishAsync hoàn tất
        return new IssueMaterialsReply { VoucherId = voucherId };
    }
}
