using System.Net;

namespace Usogarzas.Api.Tests.Common;

public sealed class ProblemDetailsTests
{
    [Fact]
    public async Task Get_RutaInexistente_Devuelve404ConProblemDetails()
    {
        // Arrange
        using var factory = new UsogarzasApiFactory();
        var client = factory.CreateClient();

        // Act
        var response = await client.GetAsync("/api/v1/no-existe");

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        response.Content.Headers.ContentType?.MediaType.ShouldBe("application/problem+json");
    }
}
