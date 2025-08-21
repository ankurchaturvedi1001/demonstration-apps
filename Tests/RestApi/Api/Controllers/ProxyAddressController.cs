using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Net.Http.Json;

namespace Api.Controllers;

[ApiController]
[Route("api/address")]
public class ProxyAddressController : ControllerBase
{
    private readonly HttpClient _httpClient;
    private readonly string _dbWorkerBaseUrl = "http://localhost:5000/api/address"; // Change to actual DbWorker URL

    public ProxyAddressController(IHttpClientFactory httpClientFactory)
    {
        _httpClient = httpClientFactory.CreateClient();
    }

    [HttpGet]
    public async Task<IActionResult> GetAddresses()
    {
        var response = await _httpClient.GetAsync(_dbWorkerBaseUrl);
        if (!response.IsSuccessStatusCode)
            return StatusCode((int)response.StatusCode, await response.Content.ReadAsStringAsync());
        var result = await response.Content.ReadAsStringAsync();
        return Content(result, "application/json");
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetAddress(int id)
    {
        var response = await _httpClient.GetAsync($"{_dbWorkerBaseUrl}/{id}");
        if (!response.IsSuccessStatusCode)
            return StatusCode((int)response.StatusCode, await response.Content.ReadAsStringAsync());
        var result = await response.Content.ReadAsStringAsync();
        return Content(result, "application/json");
    }

    [HttpPost]
    public async Task<IActionResult> CreateAddress([FromBody] object address)
    {
        var response = await _httpClient.PostAsJsonAsync(_dbWorkerBaseUrl, address);
        if (!response.IsSuccessStatusCode)
            return StatusCode((int)response.StatusCode, await response.Content.ReadAsStringAsync());
        var result = await response.Content.ReadAsStringAsync();
        return Content(result, "application/json");
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateAddress(int id, [FromBody] object address)
    {
        var response = await _httpClient.PutAsJsonAsync($"{_dbWorkerBaseUrl}/{id}", address);
        if (!response.IsSuccessStatusCode)
            return StatusCode((int)response.StatusCode, await response.Content.ReadAsStringAsync());
        var result = await response.Content.ReadAsStringAsync();
        return Content(result, "application/json");
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteAddress(int id)
    {
        var response = await _httpClient.DeleteAsync($"{_dbWorkerBaseUrl}/{id}");
        if (!response.IsSuccessStatusCode)
            return StatusCode((int)response.StatusCode, await response.Content.ReadAsStringAsync());
        var result = await response.Content.ReadAsStringAsync();
        return Content(result, "application/json");
    }
}
