// <copyright file="ArubaEsitiTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Application.ArubaEInvoicing;
using FatturaFacile.Domain.ArubaEInvoicing;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The answers of the buyer to received invoices, over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class ArubaEsitiTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Esiti = ArubaTestSupport.Root + "/esiti";
    private const string Invoices = ArubaTestSupport.Root + "/invoices-in";

    /// <summary>An invoice is accepted, the answer is listed, shown and refreshed until it is settled.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Esito_IsSentListedAndRefreshed()
    {
        var world = await factory.SeedPurchasesWorldAsync("ArubaEsito");
        var invoice = await factory.AddTransmissionAsync(world.Tenant);
        var stored = await factory.ReadRowAsync<ArubaTransmission>(invoice.Id);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var created = await client.PostJsonAsync($"{Invoices}/{invoice.Id}/esito", new { esito = "EC01" });
        var sent = await created.DataAsync(HttpStatusCode.Created);
        var id = sent.Id();
        using var list = await client.GetAtAsync(Esiti);
        using var shown = await client.GetAtAsync($"{Esiti}/{id}");
        using var refreshed = await client.PostJsonAsync($"{Esiti}/{id}/refresh", new { });
        var settled = await refreshed.DataAsync();
        var messageId = (await factory.ReadRowAsync<ArubaEsitoCommittente>(Guid.Parse(id))).MessageId!;
        factory.Gateway().SetEsitoState(messageId, new ArubaEsitoState("error", "E1", "Too late"));
        using var again = await client.PostJsonAsync($"{Esiti}/{id}/refresh", new { });

        Assert.Equal("submitted", sent.GetProperty("status").GetString());
        Assert.Equal("EC01", sent.GetProperty("esito").GetString());
        Assert.Equal(invoice.Id, sent.GetProperty("transmission_id").GetGuid());
        Assert.Equal(stored.Filename, sent.GetProperty("filename").GetString());
        Assert.Equal(stored.SdiId, sent.GetProperty("sdi_id").GetString());
        Assert.StartsWith(stored.SdiId + "_EC_", sent.GetProperty("esito_filename").GetString(), StringComparison.Ordinal);
        Assert.NotEqual(JsonValueKind.Null, sent.GetProperty("submitted_at").ValueKind);
        Assert.Equal(1, (await list.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
        Assert.Equal(id, (await shown.DataAsync()).Id());
        Assert.Equal("accepted", settled.GetProperty("status").GetString());
        Assert.Equal("accepted", (await again.DataAsync()).GetProperty("status").GetString());
        var row = await factory.ReadRowAsync<ArubaEsitoCommittente>(Guid.Parse(id));
        Assert.Equal(stored.InvoiceNumber, row.Numero);
        Assert.Equal(2026, row.Anno);
        Assert.Equal(1, row.Posizione);
    }

    /// <summary>A refusal keeps its reason; when Aruba reports an error the invoice can be answered again, once.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Esito_CanBeSentAgainAfterAnError()
    {
        var world = await factory.SeedPurchasesWorldAsync("ArubaEsitoAgain");
        var invoice = await factory.AddTransmissionAsync(world.Tenant);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var refusal = await client.PostJsonAsync($"{Invoices}/{invoice.Id}/esito", new { esito = "EC02", description = "  Wrong amount  " });
        var refused = await refusal.DataAsync(HttpStatusCode.Created);
        var messageId = (await factory.ReadRowAsync<ArubaEsitoCommittente>(Guid.Parse(refused.Id()))).MessageId!;
        using var duplicate = await client.PostJsonAsync($"{Invoices}/{invoice.Id}/esito", new { esito = "EC01" });
        factory.Gateway().SetEsitoState(messageId, new ArubaEsitoState("error", "E7", "Refused by the SDI"));
        using var refresh = await client.PostJsonAsync($"{Esiti}/{refused.Id()}/refresh", new { });
        var failed = await refresh.DataAsync();
        using var retry = await client.PostJsonAsync($"{Invoices}/{invoice.Id}/esito", new { esito = "EC01" });
        using var third = await client.PostJsonAsync($"{Invoices}/{invoice.Id}/esito", new { esito = "EC01" });

        Assert.Equal("Wrong amount", refused.GetProperty("description").GetString());
        Assert.Equal(HttpStatusCode.Conflict, duplicate.StatusCode);
        Assert.Equal("aruba_esito_already_sent", (await duplicate.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal("error", failed.GetProperty("status").GetString());
        Assert.Equal("E7", failed.GetProperty("error_code").GetString());
        Assert.Equal("Refused by the SDI", failed.GetProperty("error_description").GetString());
        Assert.Equal(HttpStatusCode.Created, retry.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, third.StatusCode);
    }

    /// <summary>The body is checked, and only a received invoice that the SDI identified can be answered.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Esito_ValidatesTheBodyAndTheInvoice()
    {
        var world = await factory.SeedPurchasesWorldAsync("ArubaEsitoInvalid");
        var received = await factory.AddTransmissionAsync(world.Tenant);
        var issued = await factory.AddTransmissionAsync(world.Tenant, ArubaDirections.Out);
        var unidentified = await factory.AddTransmissionAsync(world.Tenant, configure: t => t.SdiId = null);
        var foreign = await factory.AddTransmissionAsync(world.Foreign);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var empty = await client.PostJsonAsync($"{Invoices}/{received.Id}/esito", new { });
        using var unknown = await client.PostJsonAsync($"{Invoices}/{received.Id}/esito", new { esito = "EC09" });
        using var withoutReason = await client.PostJsonAsync($"{Invoices}/{received.Id}/esito", new { esito = "EC02" });
        using var longReason = await client.PostJsonAsync($"{Invoices}/{received.Id}/esito", new { esito = "EC02", description = new string('x', 256) });
        using var wrongType = await client.PostJsonAsync($"{Invoices}/{received.Id}/esito", new { esito = 5 });
        using var outgoing = await client.PostJsonAsync($"{Invoices}/{issued.Id}/esito", new { esito = "EC01" });
        using var otherCompany = await client.PostJsonAsync($"{Invoices}/{foreign.Id}/esito", new { esito = "EC01" });
        using var missing = await client.PostJsonAsync($"{Invoices}/{Guid.NewGuid()}/esito", new { esito = "EC01" });
        using var noIdentifier = await client.PostJsonAsync($"{Invoices}/{unidentified.Id}/esito", new { esito = "EC01" });

        Assert.True((await empty.ReadJsonAsync()).HasError("esito"));
        Assert.True((await unknown.ReadJsonAsync()).HasError("esito"));
        Assert.True((await withoutReason.ReadJsonAsync()).HasError("description"));
        Assert.True((await longReason.ReadJsonAsync()).HasError("description"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongType.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, outgoing.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, otherCompany.StatusCode);
        Assert.Equal("aruba_transmission_not_found", (await missing.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noIdentifier.StatusCode);
        Assert.Equal("aruba_esito_not_sendable", (await noIdentifier.ReadJsonAsync()).GetProperty("code").GetString());
    }

    /// <summary>A failure of Aruba is a bad gateway and the answer is not recorded.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Esito_ReportsAnArubaOutage()
    {
        var world = await factory.SeedPurchasesWorldAsync("ArubaEsitoOutage");
        var invoice = await factory.AddTransmissionAsync(world.Tenant);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        factory.Gateway().Outage = "Aruba is down.";

        try
        {
            using var response = await client.PostJsonAsync($"{Invoices}/{invoice.Id}/esito", new { esito = "EC01" });
            using var list = await client.GetAtAsync(Esiti);

            Assert.Equal(HttpStatusCode.BadGateway, response.StatusCode);
            Assert.Equal(0, (await list.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
        }
        finally
        {
            factory.Gateway().Outage = null;
        }
    }

    /// <summary>The routes need a session and the invoicing module, writes need write access, and another company's answers are not found.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Esiti_AreProtected()
    {
        var world = await factory.SeedPurchasesWorldAsync("ArubaEsitoAccess");
        var invoice = await factory.AddTransmissionAsync(world.Foreign);
        var deniedEmail = await factory.AddInvoicingDeniedMemberAsync(world.Tenant);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var denied = await factory.CreateBearerClientAsync(deniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var ghost = Guid.NewGuid();

        using var unauthenticated = await anonymous.GetAtAsync(Esiti);
        using var forbidden = await denied.GetAtAsync(Esiti);
        using var forbiddenWrite = await denied.PostJsonAsync($"{Esiti}/{ghost}/refresh", new { });
        using var readOnly = await reader.PostJsonAsync($"{Invoices}/{invoice.Id}/esito", new { esito = "EC01" });
        using var read = await reader.GetAtAsync(Esiti);
        using var missing = await owner.GetAtAsync($"{Esiti}/{ghost}");
        using var missingRefresh = await owner.PostJsonAsync($"{Esiti}/{ghost}/refresh", new { });

        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenWrite.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
        Assert.Equal(HttpStatusCode.OK, read.StatusCode);
        Assert.Equal("aruba_esito_not_found", (await missing.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.NotFound, missingRefresh.StatusCode);
    }
}
