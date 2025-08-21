using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Api.Controllers;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Moq.Protected;
using Xunit;

namespace Api.Tests;

public class ProxyAddressControllerTests
{
    private ProxyAddressController CreateController(HttpResponseMessage responseMessage)
    {
        var handlerMock = new Mock<HttpMessageHandler>();
        handlerMock.Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(responseMessage);

        var httpClient = new HttpClient(handlerMock.Object);
        var factoryMock = new Mock<IHttpClientFactory>();
        factoryMock.Setup(f => f.CreateClient(It.IsAny<string>())).Returns(httpClient);
        return new ProxyAddressController(factoryMock.Object);
    }

    [Fact]
    public async Task GetAddresses_ReturnsOk()
    {
        var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent("[]", System.Text.Encoding.UTF8, "application/json")
        };
        var controller = CreateController(response);
        var result = await controller.GetAddresses();
        Assert.IsType<ContentResult>(result);
        var content = result as ContentResult;
        Assert.Equal("application/json", content.ContentType);
        Assert.Equal("[]", content.Content);
    }

    [Fact]
    public async Task GetAddresses_ReturnsError()
    {
        var response = new HttpResponseMessage(HttpStatusCode.InternalServerError)
        {
            Content = new StringContent("error")
        };
        var controller = CreateController(response);
        var result = await controller.GetAddresses();
        var status = result as ObjectResult;
        Assert.NotNull(status);
        Assert.Equal(500, status.StatusCode);
        Assert.Equal("error", status.Value);
    }

    [Fact]
    public async Task GetAddress_ReturnsOk()
    {
        var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent("{}", System.Text.Encoding.UTF8, "application/json")
        };
        var controller = CreateController(response);
        var result = await controller.GetAddress(1);
        Assert.IsType<ContentResult>(result);
    }

    [Fact]
    public async Task CreateAddress_ReturnsCreated()
    {
        var response = new HttpResponseMessage(HttpStatusCode.Created)
        {
            Content = new StringContent("{}", System.Text.Encoding.UTF8, "application/json")
        };
        var controller = CreateController(response);
        var result = await controller.CreateAddress(new { street = "A", city = "B", state = "C", postalCode = "D", country = "E" });
        Assert.IsType<ContentResult>(result);
    }

    [Fact]
    public async Task UpdateAddress_ReturnsOk()
    {
        var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent("{}", System.Text.Encoding.UTF8, "application/json")
        };
        var controller = CreateController(response);
        var result = await controller.UpdateAddress(1, new { street = "A", city = "B", state = "C", postalCode = "D", country = "E" });
        Assert.IsType<ContentResult>(result);
    }

    [Fact]
    public async Task DeleteAddress_ReturnsNoContent()
    {
        var response = new HttpResponseMessage(HttpStatusCode.NoContent)
        {
            Content = new StringContent("")
        };
        var controller = CreateController(response);
        var result = await controller.DeleteAddress(1);
        Assert.IsType<ContentResult>(result);
    }

    [Fact]
    public async Task DeleteAddress_ReturnsNotFound()
    {
        var response = new HttpResponseMessage(HttpStatusCode.NotFound)
        {
            Content = new StringContent("not found")
        };
        var controller = CreateController(response);
        var result = await controller.DeleteAddress(1);
        var status = result as ObjectResult;
        Assert.NotNull(status);
        Assert.Equal(404, status.StatusCode);
        Assert.Equal("not found", status.Value);
    }
}
