// <copyright file="PurchaseExportTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class PurchaseExportTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = PurchasesTestSupport.ExportRoot;

    [Theory]
    [InlineData("sepa_pain_001_it")]
    [InlineData("iso_pain_001_ch")]
    public async Task Export_WithAValidRequest_AnswersServiceUnavailableUntilTheTreasuryIsPorted(string format)
    {
        var world = await factory.SeedPurchasesWorldAsync("Export");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.PostAsJsonAsync(Root, new { invoice_ids = new[] { Guid.CreateVersion7() }, format, execution_date = "2026-04-01", bank_account_id = Guid.CreateVersion7() });
        var body = await response.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
        Assert.Equal("payment_file_export_unavailable", body.GetProperty("code").GetString());
    }

    [Fact]
    public async Task Export_WithInvalidFields_ReportsThem()
    {
        var world = await factory.SeedPurchasesWorldAsync("ExportInvalid");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var empty = await client.PostAsJsonAsync(Root, new { });
        using var noInvoices = await client.PostAsJsonAsync(Root, new { invoice_ids = Array.Empty<string>(), format = "swift" });
        using var typed = await client.PostAsJsonAsync(Root, new { invoice_ids = "all", format = 4, execution_date = "soon", bank_account_id = "main" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        var emptyBody = await empty.ReadJsonAsync();
        Assert.True(emptyBody.HasError("invoice_ids"));
        Assert.True(emptyBody.HasError("format"));
        var noInvoicesBody = await noInvoices.ReadJsonAsync();
        Assert.True(noInvoicesBody.HasError("invoice_ids"));
        Assert.True(noInvoicesBody.HasError("format"));
        var typedBody = await typed.ReadJsonAsync();
        Assert.True(typedBody.HasError("invoice_ids"));
        Assert.True(typedBody.HasError("execution_date"));
        Assert.True(typedBody.HasError("bank_account_id"));
    }

    [Fact]
    public async Task Export_RequiresBothTheProcurementAndTheTreasuryModules()
    {
        var world = await factory.SeedPurchasesWorldAsync("ExportGates");
        var body = new { invoice_ids = new[] { Guid.CreateVersion7() }, format = "sepa_pain_001_it" };
        using var noProcurement = await factory.CreateBearerClientAsync(world.DeniedProcurementEmail);
        using var noTreasury = await factory.CreateBearerClientAsync(world.DeniedTreasuryEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var withoutProcurement = await noProcurement.PostAsJsonAsync(Root, body);
        using var withoutTreasury = await noTreasury.PostAsJsonAsync(Root, body);
        using var asMember = await member.PostAsJsonAsync(Root, body);
        using var asReader = await reader.PostAsJsonAsync(Root, body);

        Assert.Equal(HttpStatusCode.Forbidden, withoutProcurement.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, withoutTreasury.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, asMember.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, asReader.StatusCode);
    }
}
