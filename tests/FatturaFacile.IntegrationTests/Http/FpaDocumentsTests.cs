// <copyright file="FpaDocumentsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.Sdi;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class FpaDocumentsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Xml = "<p:FatturaElettronica xmlns:p=\"http://ivaservizi.agenziaentrate.gov.it/docs/xsd/fatture/v1.2\" versione=\"FPR12\"><FatturaElettronicaHeader/><FatturaElettronicaBody/></p:FatturaElettronica>";

    private const string Root = SdiTestSupport.EnvelopesRoot;

    [Fact]
    public async Task Envelopes_AreListedShownAndRendered_OnlyInTheirTenant()
    {
        var world = await factory.SeedSdiWorldAsync("FpaList");
        var other = await factory.SeedSdiWorldAsync("FpaListOther");
        var stored = await factory.AddEnvelopeAsync(world.Tenant, xml: Xml);
        var bare = await factory.AddEnvelopeAsync(world.Tenant);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var stranger = await factory.CreateBearerClientAsync(other.OwnerEmail);

        using var list = await client.GetAtAsync(Root + "?direction=outbound&status=transmitted&per_page=1&page=2");
        using var shown = await client.GetAtAsync($"{Root}/{stored}");
        using var rendered = await client.GetAtAsync($"{Root}/{stored}/render?style=assosoftware");
        using var missingFile = await client.GetAtAsync($"{Root}/{bare}/render");
        using var foreign = await stranger.GetAtAsync($"{Root}/{stored}");
        using var invalid = await client.GetAtAsync(Root + "?direction=sideways");

        var page = await list.ReadJsonAsync();
        Assert.Equal(2, page.GetProperty("meta").GetProperty("total").GetInt32());
        Assert.Equal(2, page.GetProperty("meta").GetProperty("kpi").GetProperty("transmitted").GetInt32());
        Assert.Single(page.GetProperty("data").EnumerateArray());
        Assert.Equal(HttpStatusCode.OK, shown.StatusCode);
        Assert.Empty((await shown.ReadJsonAsync()).GetProperty("data").GetProperty("notifications").EnumerateArray());
        Assert.Equal("text/html", rendered.Content.Headers.ContentType!.MediaType);
        Assert.Equal(HttpStatusCode.NotFound, missingFile.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreign.StatusCode);
        Assert.True((await invalid.ReadJsonAsync()).HasError("direction"));
    }

    [Fact]
    public async Task Simulate_RequiresTheSandbox_ThenRejects_AndTheRevisionGetsANewName()
    {
        var world = await factory.SeedSdiWorldAsync("FpaSimulate");
        var envelope = await factory.AddEnvelopeAsync(world.Tenant, xml: Xml);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var receipt = new { type = "NS", error_code = "00404", error_description = "Duplicate" };

        using var disabled = await client.PostAsJsonAsync($"{Root}/{envelope}/simulate", receipt);
        using var early = await client.PostAsJsonAsync($"{Root}/{envelope}/resubmit", new { });
        _ = await factory.EnableSimulatorAsync(world.Tenant);
        using var invalid = await client.PostAsJsonAsync($"{Root}/{envelope}/simulate", new { type = "ZZ" });
        using var rejected = await client.PostAsJsonAsync($"{Root}/{envelope}/simulate", receipt);
        using var shown = await client.GetAtAsync($"{Root}/{envelope}");
        using var revision = await client.PostAsJsonAsync($"{Root}/{envelope}/resubmit", new { });

        Assert.Equal(HttpStatusCode.Forbidden, disabled.StatusCode);
        Assert.Equal("sandbox_disabled", (await disabled.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal("resubmission_not_allowed", (await early.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.True((await invalid.ReadJsonAsync()).HasError("type"));
        Assert.Equal(HttpStatusCode.OK, rejected.StatusCode);
        Assert.Equal("rejected", (await rejected.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        var notification = Assert.Single((await shown.ReadJsonAsync()).GetProperty("data").GetProperty("notifications").EnumerateArray());
        Assert.Equal("NS", notification.GetProperty("type").GetString());
        Assert.Equal(HttpStatusCode.Created, revision.StatusCode);
        var data = (await revision.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("draft", data.GetProperty("status").GetString());
        Assert.Equal(envelope.ToString(), data.GetProperty("parent_fpa_document_id").GetString());
        Assert.Equal("00001", data.GetProperty("transmission_progressive").GetString());
    }

    [Fact]
    public async Task ResubmitAndSend_SendsTheInvoiceAgain()
    {
        var (client, envelope) = await ArrangeRejectedAsync("FpaSend", SdiChannels.Manual);
        using var owner = client;

        using var sent = await owner.PostAsJsonAsync($"{Root}/{envelope}/resubmit-and-send", new { });
        var data = (await sent.ReadJsonAsync()).GetProperty("data");
        using var transmissions = await owner.GetAtAsync($"{SdiTestSupport.SdiRoot}/transmissions");
        var row = Assert.Single((await transmissions.ReadJsonAsync()).GetProperty("data").EnumerateArray());

        Assert.Equal(HttpStatusCode.Created, sent.StatusCode);
        Assert.Equal("transmitted", data.GetProperty("status").GetString());
        Assert.Equal(envelope.ToString(), data.GetProperty("parent_fpa_document_id").GetString());
        Assert.Equal("sending", row.GetProperty("sdi_status").GetString());
        Assert.False(row.GetProperty("can_retry").GetBoolean());
        Assert.Equal(data.GetProperty("file_name").GetString(), row.GetProperty("file_name").GetString());
    }

    [Fact]
    public async Task ResubmitAndSend_RecordsARefusalOfTheChannel()
    {
        var (client, envelope) = await ArrangeRejectedAsync("FpaRefused", "unknown");
        using var owner = client;

        using var refused = await owner.PostAsJsonAsync($"{Root}/{envelope}/resubmit-and-send", new { });
        using var transmissions = await owner.GetAtAsync($"{SdiTestSupport.SdiRoot}/transmissions?status=failed");
        var row = Assert.Single((await transmissions.ReadJsonAsync()).GetProperty("data").EnumerateArray());

        Assert.Equal(HttpStatusCode.BadGateway, refused.StatusCode);
        Assert.Equal("sdi_provider_error", (await refused.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.True(row.GetProperty("can_retry").GetBoolean());
        Assert.Contains("unknown", row.GetProperty("last_error").GetString(), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Envelopes_RequireAuthenticationAndTheModule()
    {
        var world = await factory.SeedSdiWorldAsync("FpaAccess");
        var envelope = await factory.AddEnvelopeAsync(world.Tenant);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var unauthenticated = await anonymous.GetAtAsync(Root);
        using var forbidden = await denied.GetAtAsync(Root);
        using var readOnly = await reader.PostAsJsonAsync($"{Root}/{envelope}/resubmit", new { });
        using var unknown = await owner.PostAsJsonAsync($"{Root}/{Guid.CreateVersion7()}/resubmit-and-send", new { });

        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    private async Task<(HttpClient Client, Guid Envelope)> ArrangeRejectedAsync(string label, string channel)
    {
        var world = await factory.SeedSdiWorldAsync(label, channel);
        var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var invoice = await client.CreateInvoiceAsync(InvoicesTestSupport.Body(world.Customer));
        var envelope = await factory.AddEnvelopeAsync(world.Tenant, Guid.Parse(invoice.Id()), xml: Xml);
        _ = await factory.EnableSimulatorAsync(world.Tenant);
        using var rejection = await client.PostAsJsonAsync($"{Root}/{envelope}/simulate", new { type = "NS" });
        Assert.Equal(HttpStatusCode.OK, rejection.StatusCode);
        return (client, envelope);
    }
}
