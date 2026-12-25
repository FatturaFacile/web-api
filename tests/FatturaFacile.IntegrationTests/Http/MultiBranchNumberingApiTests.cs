// <copyright file="MultiBranchNumberingApiTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Sectional sequences, internal transfers and Art. 36 settlement of the multi-branch module, over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class MultiBranchNumberingApiTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/multi-branch";

    /// <summary>A Swiss sequence is previewed, numbered in date order and locked once used.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Sequences_AreNumberedAndLocked()
    {
        using var client = await StartAsync("SeqCh", "CH");
        var branch = await BranchAsync(client, new { branch_code = "lu", name = "Lugano", branch_type = "RetailStore", canton_code = "ti", default_language = "it" });
        var request = new { branch_id = branch, document_type = "SalesInvoice", fiscal_year = 2027, prefix_pattern = "{{BranchCode}}-{{Year}}-{{Seq}}" };

        var preview = await DataAsync(await client.PostJsonAsync($"{Root}/sequences/preview", new { branch_id = branch, fiscal_year = 2027, prefix_pattern = "{{BranchCode}}/", padding_length = 3, current_last_number = 7 }));
        using var badToken = await client.PostJsonAsync($"{Root}/sequences", new { branch_id = branch, document_type = "SalesInvoice", fiscal_year = 2027, prefix_pattern = "{{Month}}" });
        using var noActivity = await client.PostJsonAsync($"{Root}/sequences", new { branch_id = branch, document_type = "SalesInvoice", fiscal_year = 2027, prefix_pattern = "{{ActivityCode}}" });
        using var internalTransfer = await client.PostJsonAsync($"{Root}/sequences", new { branch_id = branch, document_type = "InternalTransferInvoice_Art36", fiscal_year = 2027, prefix_pattern = "T" });
        using var empty = await client.PostJsonAsync($"{Root}/sequences", new { });
        using var unknownBranch = await client.PostJsonAsync($"{Root}/sequences", new { branch_id = Guid.NewGuid(), document_type = "SalesInvoice", fiscal_year = 2027, prefix_pattern = "X" });
        var created = await DataAsync(await client.PostJsonAsync($"{Root}/sequences", request), HttpStatusCode.Created);
        var id = created.GetProperty("id").GetString();
        using var duplicate = await client.PostJsonAsync($"{Root}/sequences", request);
        using var unspecified = await client.PostJsonAsync($"{Root}/sequences/allocate", new { document_date = "2027-03-10" });
        var first = await DataAsync(await client.PostJsonAsync($"{Root}/sequences/allocate", new { sequence_id = id, document_date = "2027-03-10" }), HttpStatusCode.Created);
        var second = await DataAsync(await client.PostJsonAsync($"{Root}/sequences/allocate", new { branch_id = branch, document_type = "SalesInvoice", document_date = "2027-03-11" }), HttpStatusCode.Created);
        using var earlier = await client.PostJsonAsync($"{Root}/sequences/allocate", new { sequence_id = id, document_date = "2027-02-01" });
        using var otherYear = await client.PostJsonAsync($"{Root}/sequences/allocate", new { sequence_id = id, document_date = "2026-12-31" });
        using var noSequence = await client.PostJsonAsync($"{Root}/sequences/allocate", new { branch_id = branch, document_type = "CreditNote", document_date = "2027-03-11" });
        using var locked = await client.PutJsonAsync($"{Root}/sequences/{id}", new { prefix_pattern = "Z" });
        var unchanged = await DataAsync(await client.PutJsonAsync($"{Root}/sequences/{id}", new { branch_id = branch, fiscal_year = 2027, prefix_pattern = "{{BranchCode}}-{{Year}}-{{Seq}}", padding_length = 6 }));
        using var usedSequence = await client.DeleteAtAsync($"{Root}/sequences/{id}");
        using var usedBranch = await client.DeleteAtAsync($"{Root}/branches/{branch}");
        var listed = await DataAsync(await client.GetAtAsync($"{Root}/sequences?branch_id={branch}&document_type=SalesInvoice&fiscal_year=2027"));
        var shown = await DataAsync(await client.GetAtAsync($"{Root}/sequences/{id}"));
        using var missing = await client.GetAtAsync($"{Root}/sequences/{Guid.NewGuid()}");

        Assert.Equal("LU/008", preview.GetProperty("next_formatted").GetString());
        Assert.Equal(3, preview.GetProperty("examples").GetArrayLength());
        Assert.Equal("pattern_token_unknown", await CodeAsync(badToken, HttpStatusCode.UnprocessableEntity));
        Assert.Equal("pattern_activity_missing", await CodeAsync(noActivity, HttpStatusCode.UnprocessableEntity));
        Assert.Equal("internal_transfer_not_applicable_ch", await CodeAsync(internalTransfer, HttpStatusCode.UnprocessableEntity));
        Assert.True((await empty.ReadJsonAsync()).HasError("prefix_pattern"));
        Assert.True((await unknownBranch.ReadJsonAsync()).HasError("branch_id"));
        Assert.Equal("LU-2027-0001", created.GetProperty("next_formatted_number").GetString());
        Assert.Equal("sequence_duplicate", await CodeAsync(duplicate, HttpStatusCode.UnprocessableEntity));
        Assert.True((await unspecified.ReadJsonAsync()).HasError("sequence_id"));
        Assert.Equal("LU-2027-0001", first.GetProperty("formatted_number").GetString());
        Assert.Equal(JsonValueKind.Null, first.GetProperty("document_type_code").ValueKind);
        Assert.Equal(2, second.GetProperty("number").GetInt32());
        Assert.Equal("chronological_order_violated", await CodeAsync(earlier, HttpStatusCode.Conflict));
        Assert.Equal("document_date_outside_fiscal_year", await CodeAsync(otherYear, HttpStatusCode.UnprocessableEntity));
        Assert.Equal("sequence_not_found", await CodeAsync(noSequence, HttpStatusCode.NotFound));
        Assert.Equal("sequence_in_use", await CodeAsync(locked, HttpStatusCode.Conflict));
        Assert.Equal("LU-2027-000002", unchanged.GetProperty("last_formatted_number").GetString());
        Assert.Equal("sequence_in_use", await CodeAsync(usedSequence, HttpStatusCode.Conflict));
        Assert.Equal("branch_has_documents", await CodeAsync(usedBranch, HttpStatusCode.Conflict));
        Assert.Equal(1, listed.GetArrayLength());
        Assert.Equal("2027-03-11", shown.GetProperty("last_issued_document_date").GetString());
        Assert.Equal("sequence_not_found", await CodeAsync(missing, HttpStatusCode.NotFound));
    }

    /// <summary>Unused sequences go with their branch.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task UnusedSequences_GoWithTheBranch()
    {
        using var client = await StartAsync("SeqDrop", "CH");
        var branch = await BranchAsync(client, new { branch_code = "be", name = "Bern", branch_type = "RetailStore", canton_code = "be", default_language = "de" });
        var request = new { branch_id = branch, document_type = "PosReceipt", fiscal_year = 2027, prefix_pattern = "P" };
        var kept = await DataAsync(await client.PostJsonAsync($"{Root}/sequences", request), HttpStatusCode.Created);
        var dropped = await DataAsync(await client.PostJsonAsync($"{Root}/sequences", new { branch_id = branch, document_type = "PosReceipt", fiscal_year = 2028, prefix_pattern = "P" }), HttpStatusCode.Created);

        using var deleted = await client.DeleteAtAsync($"{Root}/sequences/{dropped.GetProperty("id").GetString()}");
        using var branchDeleted = await client.DeleteAtAsync($"{Root}/branches/{branch}");
        using var gone = await client.GetAtAsync($"{Root}/sequences/{kept.GetProperty("id").GetString()}");

        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.OK, branchDeleted.StatusCode);
        Assert.Equal("sequence_not_found", await CodeAsync(gone, HttpStatusCode.NotFound));
    }

    /// <summary>An internal transfer is numbered, booked in both registers and settled.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task InternalTransfers_AreIssuedAndSettled()
    {
        using var client = await StartAsync("Art36It", "IT");
        using var noActivities = await client.GetAtAsync($"{Root}/art36/settlement?year=2027&period_type=monthly&period=1");
        var from = await ActivityAsync(client, "a", 100);
        var to = await ActivityAsync(client, "b", 50);
        var branch = await BranchAsync(client, new { branch_code = "hq", name = "HQ", branch_type = "RetailStore", separate_vat_activity_art36_id = from });
        var transfer = new { from_activity_id = from, to_activity_id = to, transfer_date = "2027-03-10", taxable_amount = 1000, vat_rate = 22, description = "Goods" };
        using var noSequence = await client.PostJsonAsync($"{Root}/art36/transfers", transfer);
        using var mismatch = await client.PostJsonAsync($"{Root}/sequences", new { branch_id = branch, document_type = "SalesInvoice", fiscal_year = 2027, prefix_pattern = "S", sdi_series_code = "S", separate_vat_activity_art36_id = to });
        using var noSeries = await client.PostJsonAsync($"{Root}/sequences", new { branch_id = branch, document_type = "SalesInvoice", fiscal_year = 2027, prefix_pattern = "S", separate_vat_activity_art36_id = from });
        var sequence = await DataAsync(
            await client.PostJsonAsync($"{Root}/sequences", new { branch_id = branch, document_type = "InternalTransferInvoice_Art36", fiscal_year = 2027, prefix_pattern = "TR/{{ActivityCode}}/{{Seq}}", sdi_series_code = " tr ", separate_vat_activity_art36_id = from }),
            HttpStatusCode.Created);

        var issued = await DataAsync(await client.PostJsonAsync($"{Root}/art36/transfers", transfer), HttpStatusCode.Created);
        using var same = await client.PostJsonAsync($"{Root}/art36/transfers", new { from_activity_id = from, to_activity_id = from, transfer_date = "2027-03-10", taxable_amount = 1, vat_rate = 22, description = "x" });
        using var badRate = await client.PostJsonAsync($"{Root}/art36/transfers", new { from_activity_id = from, to_activity_id = to, transfer_date = "2027-03-10", taxable_amount = 1, vat_rate = 101, description = "x" });
        using var badAmount = await client.PostJsonAsync($"{Root}/art36/transfers", new { from_activity_id = from, to_activity_id = to, transfer_date = "2027-03-10", taxable_amount = 0, vat_rate = 22, description = "x" });
        using var noBranch = await client.PostJsonAsync($"{Root}/art36/transfers", new { from_activity_id = to, to_activity_id = from, transfer_date = "2027-03-10", taxable_amount = 1, vat_rate = 22, description = "x" });
        using var empty = await client.PostJsonAsync($"{Root}/art36/transfers", new { });
        using var usedActivity = await client.DeleteAtAsync($"{Root}/art36/activities/{to}");
        using var usedBranch = await client.DeleteAtAsync($"{Root}/branches/{branch}");
        var listed = await DataAsync(await client.GetAtAsync($"{Root}/art36/transfers"));
        var monthly = await DataAsync(await client.GetAtAsync($"{Root}/art36/settlement?year=2027&period_type=monthly&period=3"));
        var quarterly = await DataAsync(await client.GetAtAsync($"{Root}/art36/settlement?year=2027&period_type=quarterly&period=1&opening_credit=10"));
        using var badPeriod = await client.GetAtAsync($"{Root}/art36/settlement?year=2027&period_type=quarterly&period=5");
        using var noYear = await client.GetAtAsync($"{Root}/art36/settlement?period_type=monthly&period=1");

        Assert.Equal("no_art36_activities", await CodeAsync(noActivities, HttpStatusCode.UnprocessableEntity));
        Assert.Equal("sequence_not_found", await CodeAsync(noSequence, HttpStatusCode.NotFound));
        Assert.Equal("art36_activity_branch_mismatch", await CodeAsync(mismatch, HttpStatusCode.UnprocessableEntity));
        Assert.Equal("sdi_series_required", await CodeAsync(noSeries, HttpStatusCode.UnprocessableEntity));
        Assert.Equal("TR", sequence.GetProperty("sdi_series_code").GetString());
        Assert.Equal("TR/A/0001", issued.GetProperty("document_number").GetString());
        Assert.Equal("TD27", issued.GetProperty("document_type_code").GetString());
        Assert.Equal("B", issued.GetProperty("to_activity_code").GetString());
        Assert.Equal(220m, issued.GetProperty("vat_amount").GetDecimal());
        Assert.Equal(110m, issued.GetProperty("deductible_vat").GetDecimal());
        Assert.Equal("art36_same_activity", await CodeAsync(same, HttpStatusCode.UnprocessableEntity));
        Assert.Equal("vat_rate_invalid", await CodeAsync(badRate, HttpStatusCode.UnprocessableEntity));
        Assert.Equal("amount_invalid", await CodeAsync(badAmount, HttpStatusCode.UnprocessableEntity));
        Assert.Equal("branch_required_for_transfer", await CodeAsync(noBranch, HttpStatusCode.UnprocessableEntity));
        Assert.True((await empty.ReadJsonAsync()).HasError("from_activity_id"));
        Assert.Equal("art36_activity_in_use", await CodeAsync(usedActivity, HttpStatusCode.Conflict));
        Assert.Equal("branch_has_documents", await CodeAsync(usedBranch, HttpStatusCode.Conflict));
        Assert.Equal(1, listed.GetArrayLength());
        Assert.Equal("A", listed[0].GetProperty("from_activity_code").GetString());
        var f24 = monthly.GetProperty("consolidated").GetProperty("f24");
        Assert.Equal("6003", f24.GetProperty("tax_code").GetString());
        Assert.Equal(110m, f24.GetProperty("amount_due").GetDecimal());
        Assert.Equal(0m, monthly.GetProperty("consolidated").GetProperty("vp").GetProperty("vp2_sales_taxable").GetDecimal());
        Assert.Equal("2027-03-01", monthly.GetProperty("period_from").GetString());
        Assert.Equal(2, quarterly.GetProperty("activities").GetArrayLength());
        Assert.Equal(1m, quarterly.GetProperty("consolidated").GetProperty("vp").GetProperty("vp11_interest").GetDecimal());
        Assert.Equal("period_invalid", await CodeAsync(badPeriod, HttpStatusCode.UnprocessableEntity));
        Assert.True((await noYear.ReadJsonAsync()).HasError("year"));
    }

    /// <summary>Both branch headers win over the "branch_id" query parameter.</summary>
    /// <param name="header">The header.</param>
    /// <returns>A task.</returns>
    [Theory]
    [InlineData("X-Active-Branch-Id")]
    [InlineData("X-Branch-Id")]
    public async Task BranchHeaders_WinOverTheQueryParameter(string header)
    {
        using var client = await StartAsync(string.Create(System.Globalization.CultureInfo.InvariantCulture, $"Precedence{header.Length}"), "IT");
        var one = await BranchAsync(client, new { branch_code = "one", name = "One", branch_type = "RetailStore" });
        var two = await BranchAsync(client, new { branch_code = "two", name = "Two", branch_type = "RetailStore" });
        client.DefaultRequestHeaders.Add(header, one);

        var narrowed = await DataAsync(await client.GetAtAsync($"{Root}/branches?branch_id={two}"));

        Assert.Equal("ONE", Assert.Single(narrowed.EnumerateArray().ToList()).GetProperty("branch_code").GetString());
    }

    private static async Task<string> BranchAsync(HttpClient client, object body) =>
        (await DataAsync(await client.PostJsonAsync($"{Root}/branches", body), HttpStatusCode.Created)).GetProperty("id").GetString()!;

    private static async Task<string> ActivityAsync(HttpClient client, string code, int proRata) =>
        (await DataAsync(
            await client.PostJsonAsync($"{Root}/art36/activities", new { activity_code = code, description = "Activity " + code, regime_type = "Mandatory_Art36_Co2_4", pro_rata_deduction_pct = proRata }),
            HttpStatusCode.Created)).GetProperty("id").GetString()!;

    private static async Task<JsonElement> DataAsync(HttpResponseMessage response, HttpStatusCode expected = HttpStatusCode.OK)
    {
        Assert.Equal(expected, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data");
    }

    private static async Task<string?> CodeAsync(HttpResponseMessage response, HttpStatusCode expected)
    {
        Assert.Equal(expected, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("code").GetString();
    }

    private async Task<HttpClient> StartAsync(string label, string country)
    {
        var world = await factory.SeedInvoicingWorldAsync(label);
        _ = await factory.UseSwissPaymentsAsync(world.Tenant, country);
        return await factory.CreateBearerClientAsync(world.OwnerEmail);
    }
}
