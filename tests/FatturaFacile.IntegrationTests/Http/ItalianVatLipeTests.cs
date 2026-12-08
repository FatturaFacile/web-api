// <copyright file="ItalianVatLipeTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Xml.Linq;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.ItalianVatDeclarationTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class ItalianVatLipeTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Protocol = "12345678901234567-000001";

    [Fact]
    public async Task Generate_BuildsTheCommunicationAndReplaysTheIdempotencyKey()
    {
        using var world = await factory.SeedDeclarationWorldAsync("IvlGenerate");
        await factory.AddMonthlySettlementsAsync(world, 1, 3);
        using var first = Generation("lipe-1");
        using var second = Generation("lipe-1");

        using var created = await world.Client.SendAsync(first);
        using var replay = await world.Client.SendAsync(second);

        var data = await created.DataAsync();
        Assert.Equal((HttpStatusCode.Created, HttpStatusCode.Created), (created.StatusCode, replay.StatusCode));
        Assert.Equal("true", replay.Headers.GetValues("Idempotent-Replayed").Single());
        Assert.Equal(("validated", "balanced", "unsigned", "IT12345678903_LI_00001.xml"), (data.Text("status"), data.Text("reconciliation_status"), data.Text("signature_status"), data.Text("file_name")));
        Assert.Equal(3, data.GetProperty("settlement_ids").GetArrayLength());
        Assert.Equal(0, data.GetProperty("xsd_errors").GetArrayLength());
        Assert.Equal(("330.00", "660.00"), (data.GetProperty("totals").Text("balance"), data.GetProperty("totals").Text("output_vat")));
        Assert.Equal("330.00", data.GetProperty("reconciliation").Text("total_ledger"));
    }

    [Fact]
    public async Task IndexShowAndXml_ReadOnlyTheOwnTenant()
    {
        using var world = await factory.SeedDeclarationWorldAsync("IvlRead");
        using var other = await factory.SeedDeclarationWorldAsync("IvlForeign");
        await factory.AddMonthlySettlementsAsync(world, 1, 3);
        var id = (await world.Client.GenerateLipeAsync()).Id();

        var list = await world.Client.ReadDataAsync(LipeRoot + "?year=2025");
        var empty = await world.Client.ReadDataAsync(LipeRoot + "?year=2024");
        var foreignList = await other.Client.ReadDataAsync(LipeRoot);
        var shown = await world.Client.ReadDataAsync($"{LipeRoot}/{id}");
        using var xml = await world.Client.GetAsync(new Uri($"{LipeRoot}/{id}/xml", UriKind.Relative));
        using var foreignShow = await other.Client.GetAsync(new Uri($"{LipeRoot}/{id}", UriKind.Relative));
        using var foreignXml = await other.Client.GetAsync(new Uri($"{LipeRoot}/{id}/xml", UriKind.Relative));
        using var invalid = await world.Client.GetAsync(new Uri(LipeRoot + "?year=1999", UriKind.Relative));
        using var text = await world.Client.GetAsync(new Uri(LipeRoot + "?year=abc", UriKind.Relative));

        Assert.Equal((1, 0, 0), (list.GetArrayLength(), empty.GetArrayLength(), foreignList.GetArrayLength()));
        Assert.Equal(id, shown.Id());
        Assert.Equal(HttpStatusCode.OK, xml.StatusCode);
        Assert.Equal("application/xml", xml.Content.Headers.ContentType!.MediaType);
        Assert.Contains("IT12345678903_LI_00001.xml", xml.Content.Headers.ContentDisposition!.ToString(), StringComparison.Ordinal);
        Assert.Equal(3, XDocument.Parse(await xml.Content.ReadAsStringAsync()).Descendants().Count(e => string.Equals(e.Name.LocalName, "Modulo", StringComparison.Ordinal)));
        Assert.Equal((HttpStatusCode.NotFound, HttpStatusCode.NotFound), (foreignShow.StatusCode, foreignXml.StatusCode));
        Assert.Equal("italian_vat_lipe_not_found", (await foreignShow.ReadJsonAsync()).Code());
        Assert.Equal((HttpStatusCode.UnprocessableEntity, HttpStatusCode.UnprocessableEntity), (invalid.StatusCode, text.StatusCode));
    }

    [Fact]
    public async Task Generate_RefusesIncompleteQuartersAndInvalidBodies()
    {
        using var world = await factory.SeedDeclarationWorldAsync("IvlInvalid");
        await factory.AddMonthlySettlementsAsync(world, 1, 2);

        using var incomplete = await world.Client.PostAsJsonAsync(LipeRoot, new { year = 2025, quarter = 1 });
        using var empty = await world.Client.PostAsJsonAsync(LipeRoot, new { });
        using var types = await world.Client.PostAsJsonAsync(LipeRoot, new { year = "x", quarter = 5 });
        using var malformed = new StringContent("{", System.Text.Encoding.UTF8, "application/json");
        using var broken = await world.Client.PostAsync(new Uri(LipeRoot, UriKind.Relative), malformed);

        Assert.All(new[] { incomplete, empty, types }, r => Assert.Equal(HttpStatusCode.UnprocessableEntity, r.StatusCode));
        Assert.Equal("italian_vat_lipe_incomplete_periods", (await incomplete.ReadJsonAsync()).Code());
        Assert.Equal(["quarter", "year"], (await UsTaxTestSupport.UsTaxErrorKeysAsync(empty)).Order(StringComparer.Ordinal));
        Assert.Equal(["quarter", "year"], (await UsTaxTestSupport.UsTaxErrorKeysAsync(types)).Order(StringComparer.Ordinal));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, broken.StatusCode);
    }

    [Fact]
    public async Task SignatureReadyTransmissionAndRejection_FollowTheStateMachine()
    {
        using var world = await factory.SeedDeclarationWorldAsync("IvlFlow");
        await factory.AddMonthlySettlementsAsync(world, 1, 3);
        var id = (await world.Client.GenerateLipeAsync()).Id();
        var route = $"{LipeRoot}/{id}";
        var signature = await world.Client.SignatureBodyAsync(id);
        var wrong = await world.Client.SignatureBodyAsync(id);

        using var unsigned = await world.Client.PostAsync(new Uri(route + "/ready", UriKind.Relative), null);
        using var early = await world.Client.PostAsJsonAsync(route + "/transmission", new { protocol = Protocol });
        using var premature = await world.Client.PostAsJsonAsync(route + "/rejection", new { reason = "No" });
        using var forged = await world.Client.PostAsJsonAsync(route + "/signature", new { signature = "bm9wZQ==", certificate = "not a certificate" });
        var afterForged = await world.Client.ReadDataAsync(route);
        using var signed = await world.Client.PostAsJsonAsync(route + "/signature", signature);
        using var ready = await world.Client.PostAsync(new Uri(route + "/ready", UriKind.Relative), null);
        using var transmitted = await world.Client.PostAsJsonAsync(route + "/transmission", new { protocol = Protocol, transmitted_at = "2025-05-20T10:00:00+02:00" });
        using var locked = await world.Client.PostAsJsonAsync(LipeRoot, new { year = 2025, quarter = 1 });
        using var resigned = await world.Client.PostAsJsonAsync(route + "/signature", wrong);
        using var rejected = await world.Client.PostAsJsonAsync(route + "/rejection", new { reason = "Wrong period" });
        var rebuilt = await world.Client.GenerateLipeAsync();

        Assert.All(new[] { unsigned, early, premature, forged, resigned }, r => Assert.Equal(HttpStatusCode.UnprocessableEntity, r.StatusCode));
        Assert.Equal("italian_vat_lipe_not_ready", (await unsigned.ReadJsonAsync()).Code());
        Assert.Equal("italian_vat_lipe_signature_invalid", (await forged.ReadJsonAsync()).Code());
        Assert.Equal("italian_vat_lipe_not_signable", (await resigned.ReadJsonAsync()).Code());
        Assert.Equal(("validated", "invalid"), (afterForged.Text("status"), afterForged.Text("signature_status")));
        Assert.All(new[] { signed, ready, transmitted, rejected }, r => Assert.Equal(HttpStatusCode.OK, r.StatusCode));
        Assert.Equal("signed", (await signed.DataAsync()).Text("status"));
        Assert.Equal("ready", (await ready.DataAsync()).Text("status"));
        var sent = await transmitted.DataAsync();
        Assert.Equal(("transmitted", Protocol, "2025-05-20T08:00:00+00:00"), (sent.Text("status"), sent.Text("transmission_protocol"), sent.Text("transmitted_at")));
        Assert.Equal(HttpStatusCode.Conflict, locked.StatusCode);
        Assert.Equal("italian_vat_lipe_already_transmitted", (await locked.ReadJsonAsync()).Code());
        Assert.Equal("Wrong period", (await rejected.DataAsync()).Text("rejection_reason"));
        Assert.Equal((id, "validated", "unsigned"), (rebuilt.Id(), rebuilt.Text("status"), rebuilt.Text("signature_status")));
    }

    [Fact]
    public async Task Actions_RefuseInvalidBodiesAndForeignCommunications()
    {
        using var world = await factory.SeedDeclarationWorldAsync("IvlActions");
        using var other = await factory.SeedDeclarationWorldAsync("IvlStranger");
        await factory.AddMonthlySettlementsAsync(world, 1, 3);
        var route = $"{LipeRoot}/{(await world.Client.GenerateLipeAsync()).Id()}";

        var reconciled = await world.Client.PostAsync(new Uri(route + "/reconcile", UriKind.Relative), null);
        using var signature = await world.Client.PostAsJsonAsync(route + "/signature", new { });
        using var transmission = await world.Client.PostAsJsonAsync(route + "/transmission", new { protocol = "12", transmitted_at = "soon" });
        using var rejection = await world.Client.PostAsJsonAsync(route + "/rejection", new { reason = new string('x', 1001) });
        using var foreignReconcile = await other.Client.PostAsync(new Uri(route + "/reconcile", UriKind.Relative), null);
        using var foreignReady = await other.Client.PostAsync(new Uri(route + "/ready", UriKind.Relative), null);
        using var foreignSignature = await other.Client.PostAsJsonAsync(route + "/signature", new { signature = "c2ln", certificate = "x" });
        using var foreignTransmission = await other.Client.PostAsJsonAsync(route + "/transmission", new { protocol = Protocol });
        using var foreignRejection = await other.Client.PostAsJsonAsync(route + "/rejection", new { reason = "x" });

        Assert.Equal(HttpStatusCode.OK, reconciled.StatusCode);
        Assert.Equal("balanced", (await reconciled.DataAsync()).Text("reconciliation_status"));
        reconciled.Dispose();
        Assert.Equal(["certificate", "signature"], (await UsTaxTestSupport.UsTaxErrorKeysAsync(signature)).Order(StringComparer.Ordinal));
        Assert.Equal(["protocol", "transmitted_at"], (await UsTaxTestSupport.UsTaxErrorKeysAsync(transmission)).Order(StringComparer.Ordinal));
        Assert.Equal(["reason"], await UsTaxTestSupport.UsTaxErrorKeysAsync(rejection));
        Assert.All(
            new[] { foreignReconcile, foreignReady, foreignSignature, foreignTransmission, foreignRejection },
            r => Assert.Equal(HttpStatusCode.NotFound, r.StatusCode));
    }

    private static HttpRequestMessage Generation(string key)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, LipeRoot) { Content = JsonContent.Create(new { year = 2025, quarter = 1 }) };
        request.Headers.Add("Idempotency-Key", key);
        return request;
    }
}
