using System.Net.Http.Json;
using System.Net;

var apiBaseUrl= args.Length>0 ? args[0] : "http://localhost:5000";

using var client = new HttpClient{BaseAddress = new Uri(apiBaseUrl)};

var supplies = await http.GetFromJsonAsync<List<SupplyDto>>("/api/supplies");

Console.WriteLine("Danh sach vat tu dang co: ");
foreach(var supply in supplies)
{
    Console.WriteLine($"- {supply.Id} - {supply.Name} - {(supply.isPurchased ? "Da mua" : "Chua mua")}");
}

var selectedSupplyId = supplies?.FirstOrDefault()?.Id ?? 1;

var createSupply = new CreateSupplyRequest(
    Name:"Cam",
    isPurchased:false
);

var createResponse = await http.PostAsJsonAsync(
    $"/api/supplies", createRequest
);

record SupplyDto(
    int Id,
    string Name,
    bool isPurchased
);

record CreateSupplyRequest(
    string Name,
    bool isPurchased
);

record ApiError(
    string Code,
    string Message
);
