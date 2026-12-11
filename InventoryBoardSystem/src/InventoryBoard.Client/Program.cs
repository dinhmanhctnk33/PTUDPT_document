using System.Net.Http.Json;
using System.Net;
using Microsoft.AspNetCore.SignalR.Client;

var apiBaseUrl= args.Length>0 ? args[0] : "http://localhost:5000";

using var http = new HttpClient{BaseAddress = new Uri(apiBaseUrl)};

//C1. Tạo HubConnection để kết nối tới hub SignalR
await using var hubConnection = new HubConnectionBuilder()
    .WithUrl($"{apiBaseUrl}/hubs/supplies")
    .Build();


//C1. Đăng ký handler nhận SupplyCreated từ server
hubConnection.On<SupplyItem>("SupplyCreated", supply =>
{
    Console.WriteLine($"[NEW] {supply.Id} - {supply.Name}");
});

//D2. Đăng ký handler nhận SupplyUpdated từ server
hubConnection.On<SupplyItem>("SupplyUpdated", supply =>
{
    Console.WriteLine($"[UPDATED] {supply.Id} - {supply.Name} - {(supply.IsPurchased ? "Da mua" : "Chua mua")}");
});

//C1. Mở kết nối tới hub SignalR
await hubConnection.StartAsync();
Console.WriteLine($"Da ket noi toi hub SignalR: {hubConnection.ConnectionId}");

//Lấy danh sách vật tư hiện có từ server
var supplies = await http.GetFromJsonAsync<List<SupplyItem>>("/api/supplies") ?? [];
if(supplies.Count == 0)
{
    Console.WriteLine("Khong co vat tu nao trong danh sach");
}else{
    Console.WriteLine("Danh sach vat tu dang co: ");
    foreach(var supply in supplies)
    {
        Console.WriteLine($"- {supply.Id} - {supply.Name} - {(supply.IsPurchased ? "Da mua" : "Chua mua")}");
    }
}

//D1. Gửi yêu cầu PUT để cập nhật trạng thái vật tư
var updateRequest = await http.PutAsJsonAsync("/api/supplies/1", new UpdateSupplyRequest(true));
if(updateRequest.IsSuccessStatusCode)
{
    var updatedSupply = await updateRequest.Content.ReadFromJsonAsync<SupplyItem>();
    Console.WriteLine($"[HTTP 200 OK] {updatedSupply?.Id} - {updatedSupply?.Name} - {(updatedSupply?.IsPurchased == true ? "Da mua" : "Chua mua")}");
}
else
{
    var error = await updateRequest.Content.ReadFromJsonAsync<ApiError>();
    Console.WriteLine($"[ERROR] {error?.Code} - {error?.Message}");
}

//C2. Nhập tên vật tư từ người dùng và gửi yêu cầu POST tới server để tạo mới vật tư
// Console.WriteLine("Nhap ten vat tu can bo sung: ");
// while (true)
// {
//     Console.Write("> Ten vat tu: ");
//     var name = Console.ReadLine();

//     if(string.Equals(name, "exit", StringComparison.OrdinalIgnoreCase))
//     {
//         break;
//     }

//     var createRequest = new CreateSupplyRequest(name ?? string.Empty);
//     var response = await http.PostAsJsonAsync("/api/supplies", createRequest);
//     if(response.StatusCode == HttpStatusCode.Created)
//     {
//         var newSupply = await response.Content.ReadFromJsonAsync<SupplyItem>();
//         Console.WriteLine($"[CREATED] {newSupply?.Id} - {newSupply?.Name}");
//     }
//     else
//     {
//         var error = await response.Content.ReadFromJsonAsync<ApiError>();
//         Console.WriteLine($"[ERROR] {error?.Code} - {error?.Message}");
//     }
// }

//C2. Nhập tên vật tư từ người dùng và gửi yêu cầu POST tới server để tạo mới vật tư
Console.WriteLine("Nhap ten vat tu can bo sung:");
Console.Write("Ten vat tu: ");
var name = Console.ReadLine();
var createRequest =  new CreateSupplyRequest(name ?? string.Empty);
var response = await http.PostAsJsonAsync("/api/supplies", createRequest);
if(response.StatusCode == HttpStatusCode.Created)
{
    var newSupply = await response.Content.ReadFromJsonAsync<SupplyItem>();
    Console.WriteLine($"[CREATED] {newSupply?.Id} - {newSupply?.Name}");
    return;
}
else
{
    var error = await response.Content.ReadFromJsonAsync<ApiError>();
    Console.WriteLine($"[ERROR] {error?.Code} - {error?.Message}");
    return;
}


record SupplyItem(
    int Id,
    string Name,
    bool IsPurchased
);

record CreateSupplyRequest(
    string Name
);

record UpdateSupplyRequest(
    bool IsPurchased
);

record ApiError(
    string Code,
    string Message
);
