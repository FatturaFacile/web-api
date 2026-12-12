// <copyright file="TreasuryOpenBankingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The open banking routes with the sandbox provider: consents, account, statement pulls and payments.</summary>
/// <param name="factory">The API host.</param>
public sealed class TreasuryOpenBankingTests(OpenBankingSandboxFactory factory) : IClassFixture<OpenBankingSandboxFactory>
{
    private const string OpenBanking = "/api/v1/treasury/open-banking";
    private const string Iban = "IT60X0542811101000000123456";

    [Fact]
    public async Task Consents_AreCreated_Read_AndPulledOnce()
    {
        var world = await factory.SeedInvoicingWorldAsync("TrOpenBank");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var status = await client.GetAtAsync($"{OpenBanking}/status");
        using var invalid = await client.PostAsJsonAsync($"{OpenBanking}/consents", new { iban = "nope" });
        using var created = await client.PostAsJsonAsync($"{OpenBanking}/consents", new { iban = Iban });
        var consent = (await created.ReadJsonAsync()).GetProperty("data").Id();
        using var account = await client.GetAtAsync($"{OpenBanking}/consents/{consent}/account?from=2026-01-01&to=2026-01-02");
        using var badDate = await client.GetAtAsync($"{OpenBanking}/consents/{consent}/account?from=x&to=y");
        using var unknown = await client.GetAtAsync($"{OpenBanking}/consents/{Guid.NewGuid()}/account");
        var period = new { from = "2026-01-01", to = "2026-01-02", auto_reconcile = false };
        using var first = await client.PostAsJsonAsync($"{OpenBanking}/consents/{consent}/sync", period);
        using var second = await client.PostAsJsonAsync($"{OpenBanking}/consents/{consent}/sync", period);
        using var future = await client.PostAsJsonAsync($"{OpenBanking}/consents/{consent}/sync", new { to = "2999-01-01" });
        using var reversed = await client.PostAsJsonAsync($"{OpenBanking}/consents/{consent}/sync", new { from = "2026-01-02", to = "2026-01-01" });
        using var byDefault = await client.PostAsync(new Uri($"{OpenBanking}/consents/{consent}/sync", UriKind.Relative), content: null);
        using var connections = await client.GetAtAsync($"{OpenBanking}/consents");
        using var runs = await client.GetAtAsync($"{OpenBanking}/sync-runs");

        Assert.Equal("sandbox", (await status.ReadJsonAsync()).GetProperty("data").GetProperty("driver").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal(6, (await account.ReadJsonAsync()).GetProperty("data").GetProperty("transactions").GetArrayLength());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badDate.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        var firstRun = (await first.ReadJsonAsync()).GetProperty("data");
        var secondRun = (await second.ReadJsonAsync()).GetProperty("data");
        Assert.Equal((6, 6), (firstRun.GetProperty("imported").GetInt32(), firstRun.GetProperty("fetched").GetInt32()));
        Assert.Equal((0, 6), (secondRun.GetProperty("imported").GetInt32(), secondRun.GetProperty("duplicates").GetInt32()));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, future.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, reversed.StatusCode);
        Assert.Equal(HttpStatusCode.OK, byDefault.StatusCode);
        Assert.True((await connections.ReadJsonAsync()).GetProperty("data")[0].GetProperty("is_active").GetBoolean());
        Assert.Equal(3, (await runs.ReadJsonAsync()).GetProperty("data").GetArrayLength());
    }

    [Fact]
    public async Task Payments_AreInitiated_AndRefreshed()
    {
        var world = await factory.SeedInvoicingWorldAsync("TrObPay");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var created = await client.PostAsJsonAsync($"{OpenBanking}/consents", new { iban = Iban });
        var consent = (await created.ReadJsonAsync()).GetProperty("data").Id();
        object Body(Guid? invoice = null, string? consentId = null) => new
        {
            consent_id = consentId ?? consent,
            creditor_iban = "DE89370400440532013000",
            creditor_name = "Supplier",
            amount = 12.5m,
            currency = "EUR",
            passive_invoice_id = invoice,
        };

        using var paid = await client.PostAsJsonAsync($"{OpenBanking}/payments", Body());
        using var unknownInvoice = await client.PostAsJsonAsync($"{OpenBanking}/payments", Body(Guid.NewGuid()));
        using var unknownConsent = await client.PostAsJsonAsync($"{OpenBanking}/payments", Body(consentId: Guid.NewGuid().ToString()));
        using var invalid = await client.PostAsJsonAsync($"{OpenBanking}/payments", new { });
        var payment = (await paid.ReadJsonAsync()).GetProperty("data").Id();
        using var shown = await client.GetAtAsync($"{OpenBanking}/payments/{payment}");
        using var missing = await client.GetAtAsync($"{OpenBanking}/payments/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.Created, paid.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownInvoice.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownConsent.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal("simulated", (await shown.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }
}
