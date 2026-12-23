using Grpc.Core;
using Grpc.Net.Client;
using WorkshopMaterials;

if (args.Length < 2)
{
    Console.WriteLine("Cách dùng: dotnet run --project Client -- <ma_mat_hang> <so_luong>");
    return;
}

var itemCode = args[0];
if (!int.TryParse(args[1], out var quantity))
{
    Console.WriteLine("Số lượng phải là số nguyên.");
    return;
}

// Đổi URL theo đúng port mà Server đang lắng nghe
const string serverAddress = "http://localhost:5000";
using var channel = GrpcChannel.ForAddress(serverAddress);
var client = new MaterialService.MaterialServiceClient(channel);

try
{
    // Yêu cầu 9: Đặt deadline 3 giây
    var reply = await client.IssueMaterialsAsync(
        new IssueMaterialsRequest
        {
            ItemCode = itemCode,
            Quantity = quantity
        },
        deadline: DateTime.UtcNow.AddSeconds(3));

    Console.WriteLine($"Lập phiếu thành công! Mã phiếu: {reply.VoucherId}");
}
catch (RpcException ex) when (ex.StatusCode == StatusCode.DeadlineExceeded)
{
    Console.WriteLine($"[LỖI HẾT HẠN] Quá thời gian chờ 3 giây khi gọi dịch vụ: {ex.Status.Detail}");
}
catch (RpcException ex) when (ex.StatusCode == StatusCode.InvalidArgument)
{
    Console.WriteLine($"[LỖI DỮ LIỆU] Dữ liệu gửi lên không hợp lệ: {ex.Status.Detail}");
}
catch (RpcException ex)
{
    Console.WriteLine($"[LỖI gRPC] {ex.StatusCode}: {ex.Status.Detail}");
}
