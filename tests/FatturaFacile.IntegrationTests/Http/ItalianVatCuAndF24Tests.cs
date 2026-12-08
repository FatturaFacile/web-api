// <copyright file="ItalianVatCuAndF24Tests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.ItalianTaxTestSupport;
using static FatturaFacile.IntegrationTests.Support.ItalianVatPlafondTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// HTTP tests of the Certificazione Unica and F24 endpoints.
/// </summary>
/// <param name="factory">The factory.</param>
public sealed class ItalianVatCuAndF24Tests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Cu_IsBuiltValidatedIssuedAndExported()
    {
        using var world = await factory.SeedItalianTaxWorldAsync("CuFlow");
        using var other = await factory.SeedItalianTaxWorldAsync("CuFlowOther");

        using var nothing = await world.Client.PostAsJsonAsync($"{CuRoot}/2025/issue", new { });
        using var built = await PostWithKeyAsync(world.Client, $"{CuRoot}/2025/build", new { }, "cu-build-1");
        using var replay = await PostWithKeyAsync(world.Client, $"{CuRoot}/2025/build", new { }, "cu-build-1");
        var validation = await world.Client.ReadDataAsync($"{CuRoot}/2025/validation");
        using var file = await world.Client.GetAsync($"{CuRoot}/2025/file");
        using var issued = await world.Client.PostAsJsonAsync($"{CuRoot}/2025/issue", new { });
        var listed = await world.Client.ReadDataAsync($"{CuRoot}/2025");

        Assert.Equal("italian_vat_cu_nothing_to_issue", (await nothing.ReadJsonAsync()).Code());
        Assert.Equal((HttpStatusCode.OK, HttpStatusCode.OK, HttpStatusCode.OK), (built.StatusCode, replay.StatusCode, issued.StatusCode));
        var json = await built.ReadJsonAsync();
        Assert.Equal("Certifications built", json.GetProperty("message").GetString());
        var row = Assert.Single(json.GetProperty("data").EnumerateArray());
        Assert.Equal(("Rossi Mario", "1220.00", "220.00", "1000.00", "200.00", "40.00", "validated"), (row.Text("recipient_name"), row.Text("gross_amount"), row.Text("non_taxable_amount"), row.Text("taxable_amount"), row.Text("withheld_amount"), row.Text("contributions_amount"), row.Text("status")));
        Assert.True(validation.GetProperty("valid").GetBoolean());
        Assert.Equal(("text/plain", "IT12345678903_CU_2025.txt"), (file.Content.Headers.ContentType!.MediaType, file.Content.Headers.ContentDisposition!.FileName));
        Assert.Equal(7 * 1900, (await file.Content.ReadAsByteArrayAsync()).Length);
        Assert.Equal("issued", Assert.Single(listed.EnumerateArray()).Text("status"));
        Assert.Empty((await other.Client.ReadDataAsync($"{CuRoot}/2025")).EnumerateArray());

        using var pdf = await world.Client.GetAsync($"{CuRoot}/certifications/{row.Id()}/pdf");
        using var foreign = await other.Client.GetAsync($"{CuRoot}/certifications/{row.Id()}/pdf");
        using var empty = await world.Client.GetAsync($"{CuRoot}/2024/file");

        Assert.Equal((HttpStatusCode.ServiceUnavailable, HttpStatusCode.NotFound, HttpStatusCode.UnprocessableEntity), (pdf.StatusCode, foreign.StatusCode, empty.StatusCode));
        Assert.Equal("italian_vat_cu_export_invalid", (await empty.ReadJsonAsync()).Code());
    }

    [Fact]
    public async Task F24_IsSynchronisedPaidAndReconciled()
    {
        using var world = await factory.SeedItalianTaxWorldAsync("F24Flow");
        using var other = await factory.SeedItalianTaxWorldAsync("F24FlowOther");

        _ = await world.Client.PostAsJsonAsync($"{F24Root}/2025/sync", new { });
        using var synced = await world.Client.PostAsJsonAsync($"{F24Root}/2025/sync", new { });
        var rows = await synced.DataAsync();
        var id = rows[0].Id();
        var body = new { amount = 205.5, paid_at = "2025-04-10", reference = "R1" };
        using var paid = await PostWithKeyAsync(world.Client, $"{F24Root}/payments/{id}/payments", body, "f24-pay-1");
        using var replay = await PostWithKeyAsync(world.Client, $"{F24Root}/payments/{id}/payments", body, "f24-pay-1");
        using var invalid = await world.Client.PostAsJsonAsync($"{F24Root}/payments/{id}/payments", new { amount = 0 });
        using var types = await world.Client.PostAsJsonAsync($"{F24Root}/payments/{id}/payments", new { amount = "x", paid_at = "y" });
        using var foreign = await other.Client.PostAsJsonAsync($"{F24Root}/payments/{id}/payments", body);
        var listed = await world.Client.ReadDataAsync($"{F24Root}/2025");
        var reconciliation = await world.Client.ReadDataAsync($"{F24Root}/2025/reconciliation");

        Assert.Equal(2, rows.GetArrayLength());
        Assert.Equal(("1040", "200.00", "0.00", "2025-04-16", "due"), (rows[0].Text("tax_code"), rows[0].Text("amount_due"), rows[0].Text("amount_paid"), rows[0].Text("due_date"), rows[0].Text("status")));
        Assert.Equal((HttpStatusCode.OK, HttpStatusCode.OK, HttpStatusCode.UnprocessableEntity, HttpStatusCode.UnprocessableEntity, HttpStatusCode.NotFound), (paid.StatusCode, replay.StatusCode, invalid.StatusCode, types.StatusCode, foreign.StatusCode));
        Assert.Equal(("205.50", "overpaid", "R1"), (listed[0].Text("amount_paid"), listed[0].Text("status"), listed[0].Text("f24_reference")));
        Assert.Equal(("0.00", "240.00", "205.50", "34.50", "unbalanced"), (reconciliation.Text("certified_withheld") ?? string.Empty, reconciliation.Text("f24_due"), reconciliation.Text("f24_paid"), reconciliation.Text("unpaid"), reconciliation.Text("status")));
        Assert.Empty((await other.Client.ReadDataAsync($"{F24Root}/2025")).EnumerateArray());
    }
}
