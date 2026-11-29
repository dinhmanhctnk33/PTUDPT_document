using System.Net.Http.Json;
using System.Net;

var apiBaseUrl= args.Length>0 ? args[0] : "http://localhost:5000";

using var http = new HttpClient{BaseAddress = new Uri(apiBaseUrl)};

var supplies = await http.GetFromJsonAsync<List<SupplyDto>>("/api/supplies");

Console.WriteLine("Danh sach vat tu dang co: ");
foreach(var supply in supplies)
{
    Console.WriteLine($"- {supply.Id} - {supply.Name} - {(supply.isPurchased ? "Da mua" : "Chua mua")}");
}

var selectedSupplyId = supplies?.FirstOrDefault()?.Id ?? 1;

var createRequest = new CreateSupplyRequest(
    Name: "Cam",
    isPurchased: false
);

var createSupply = new CreateSupplyRequest(
    Name:"Cam",
    isPurchased:false
);

var createResponse = await http.PostAsJsonAsync(
    $"/api/supplies", createRequest
);

if(createResponse.StatusCode != HttpStatusCode.Created)
{
    await PrintApiError(createResponse);
    return;
}
var invalidResponse = await http.PostAsJsonAsync(
    $"/api/supplies/{selectedSupplyId}", new CreateSupplyRequest(
        Name:"", 
        isPurchased:false
    )
);

Console.WriteLine();
Console.WriteLine($"Thu gui request loi:{(int)invalidResponse.StatusCode} {invalidResponse.StatusCode}");

await PrintApiError(invalidResponse);
static async Task PrintApiError(HttpResponseMessage response)
{
    if (response.IsSuccessStatusCode)
    {
        return;
    }
    var error = await response.Content.ReadFromJsonAsync<ApiError>();
    Console.WriteLine($"Error:{error?.Code}-{error?.Message}");
}

var createdSupply = await createResponse.Content.ReadFromJsonAsync<SupplyDto>();
Console.WriteLine();
Console.WriteLine($"Da tao vat tu moi: {createdSupply?.Id}");
Console.WriteLine($"Trang thai ban dau:{createdSupply?.isPurchased}");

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
