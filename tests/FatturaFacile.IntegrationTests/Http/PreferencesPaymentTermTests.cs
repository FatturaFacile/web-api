// <copyright file="PreferencesPaymentTermTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class PreferencesPaymentTermTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Invoice = "/api/v1/settings/preferences/invoice";
    private const string Terms = CatalogTestSupport.Root + "/payment-terms";

    [Fact]
    public async Task DefaultPaymentTerm_ReferencingAnExistingTerm_IsStored()
    {
        var world = await factory.SeedCatalogWorldAsync("PrefTerm");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var term = await http.CreateAsync(Terms, new { code = "NET30", name = "Net 30" });

        using var response = await http.PutAsJsonAsync(Invoice, new { default_payment_term_id = term.Id() });
        var data = await response.DataAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(term.Id(), data.GetProperty("default_payment_term_id").GetString());
    }

    [Fact]
    public async Task DefaultPaymentTerm_UnknownOrForeign_IsAValidationProblem()
    {
        var world = await factory.SeedCatalogWorldAsync("PrefTermBad");
        var other = await factory.SeedCatalogWorldAsync("PrefTermOther");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var otherHttp = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var foreignTerm = await otherHttp.CreateAsync(Terms, new { code = "NET60", name = "Net 60" });

        using var unknown = await http.PutAsJsonAsync(Invoice, new { default_payment_term_id = Guid.CreateVersion7() });
        using var foreign = await http.PutAsJsonAsync(Invoice, new { default_payment_term_id = foreignTerm.Id() });
        using var notAUuid = await http.PutAsJsonAsync(Invoice, new { default_payment_term_id = "nope" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknown.StatusCode);
        Assert.True((await unknown.ReadJsonAsync()).HasError("default_payment_term_id"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, foreign.StatusCode);
        Assert.True((await foreign.ReadJsonAsync()).HasError("default_payment_term_id"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, notAUuid.StatusCode);
        Assert.True((await notAUuid.ReadJsonAsync()).HasError("default_payment_term_id"));
    }

    [Fact]
    public async Task DefaultPaymentTerm_NullOrAbsent_SkipsTheExistenceCheck()
    {
        var world = await factory.SeedCatalogWorldAsync("PrefTermNull");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var cleared = await http.PutAsJsonAsync(Invoice, new { default_payment_term_id = (string?)null });
        using var absent = await http.PutAsJsonAsync(Invoice, new { });

        Assert.Equal(HttpStatusCode.OK, cleared.StatusCode);
        Assert.Equal(HttpStatusCode.OK, absent.StatusCode);
    }
}
