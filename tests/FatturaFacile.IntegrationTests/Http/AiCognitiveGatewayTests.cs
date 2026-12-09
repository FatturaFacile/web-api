// <copyright file="AiCognitiveGatewayTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class AiCognitiveGatewayTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = AiCognitiveTestSupport.Root;

    [Fact]
    public async Task Extract_WithTheDefaultGateway_ExplainsThatNoProviderIsEnabled()
    {
        var world = await factory.SeedAiWorldAsync("NoProvider");
        using var sales = await factory.CreateBearerClientAsync(world.SalesEmail);

        using var response = await sales.PostAsJsonAsync(Root + "/suggestions/extract", new { kind = "contact", source_type = "email", text = "Please create the customer Rossi SA in Zurich." });

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal("ai_no_provider", await response.ProblemCodeAsync());
    }

    [Fact]
    public async Task Extract_WithAnEnabledProviderButNoAdapter_ReportsTheServiceAsUnavailable()
    {
        var world = await factory.SeedAiWorldAsync("NoAdapter");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var provider = await owner.PutAsJsonAsync(Root + "/settings/providers/ollama", new { is_enabled = true, is_default = true, max_data_classification = "internal", pii_masking_enabled = true });

        using var response = await owner.PostAsJsonAsync(Root + "/suggestions/extract", new { kind = "contact", source_type = "email", text = "Please create the customer Rossi SA in Zurich." });

        Assert.Equal(HttpStatusCode.OK, provider.StatusCode);
        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
        Assert.Equal("ai_gateway_unavailable", await response.ProblemCodeAsync());
    }
}
