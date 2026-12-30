// <copyright file="TesseraSanitariaTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Sales;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>HTTP tests of the Tessera Sanitaria routes.</summary>
/// <param name="factory">The application factory.</param>
public sealed class TesseraSanitariaTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/tessera-sanitaria";
    private const string PatientCode = "VRDLGU70A01H501X";
    private const string OwnerCode = "RSSMRA80A01H501U";

    [Fact]
    public async Task Flow_IsOffByDefault_AndRefusesFlagsUntilEnabled()
    {
        var world = await factory.SeedInvoicingWorldAsync("StsDisabled");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var document = await AddDocumentAsync(world.Tenant, "RC-1", 100m);

        var settings = await DataAsync(await client.GetAtAsync($"{Root}/settings"));
        using var refused = await client.PostJsonAsync($"{Root}/expenses", Flag(document));
        var body = await refused.ReadJsonAsync();

        Assert.False(settings.GetProperty("is_enabled").GetBoolean());
        Assert.Equal("professional", settings.GetProperty("subject_type").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, refused.StatusCode);
        Assert.Equal("tessera_sanitaria_disabled", body.GetProperty("code").GetString());
    }

    [Fact]
    public async Task Settings_KeepUnsentValues_AndNeverReturnTheOwnerCode()
    {
        var world = await factory.SeedInvoicingWorldAsync("StsSettings");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var invalid = await client.PutJsonAsync($"{Root}/settings", new { subject_type = "clinic", owner_fiscal_code = "SHORT", region_code = "0300" });
        var errors = await invalid.ReadJsonAsync();
        _ = await DataAsync(await client.PutJsonAsync($"{Root}/settings", new { is_enabled = true, subject_type = "structure", owner_fiscal_code = OwnerCode, region_code = "030", asl_code = "201", ssa_code = "123456" }));
        using var changed = await client.PutJsonAsync($"{Root}/settings", new { is_enabled = false });
        var text = await changed.Content.ReadAsStringAsync();
        var stored = await factory.InGlobalScopeAsync(ctx => ctx.Set<Domain.HealthExpenses.HealthExpenseSetting>().IgnoreQueryFilters().SingleAsync(s => s.TenantId == world.Tenant));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.True(errors.HasError("is_enabled"));
        Assert.True(errors.HasError("subject_type"));
        Assert.True(errors.HasError("owner_fiscal_code"));
        Assert.True(errors.HasError("region_code"));
        Assert.Contains("\"subject_type\":\"structure\"", text, StringComparison.Ordinal);
        Assert.Contains("\"asl_code\":\"201\"", text, StringComparison.Ordinal);
        Assert.DoesNotContain(OwnerCode, text, StringComparison.Ordinal);
        Assert.NotNull(stored.OwnerFiscalCodeProtected);
        Assert.DoesNotContain(OwnerCode, stored.OwnerFiscalCodeProtected, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Flag_ProtectsThePatientCode_AndExportsThePublishedFields()
    {
        var world = await factory.SeedInvoicingWorldAsync("StsExport");
        using var client = await EnabledClientAsync(world.OwnerEmail);
        var document = await AddDocumentAsync(world.Tenant, "RC-7", 100m);

        using var created = await client.PostJsonAsync($"{Root}/expenses", Flag(document));
        var createdText = await created.Content.ReadAsStringAsync();
        var expense = await DataAsync(created, HttpStatusCode.Created);
        var id = expense.GetProperty("id").GetString();
        using var shown = await client.GetAtAsync($"{Root}/expenses/{id}");
        using var listed = await client.GetAtAsync($"{Root}/expenses?year=2026");
        var export = await DataAsync(await client.GetAtAsync($"{Root}/export?year=2026"));
        using var csv = await client.GetAtAsync($"{Root}/export?year=2026&format=csv");
        var csvText = await csv.Content.ReadAsStringAsync();
        var stored = await factory.InGlobalScopeAsync(ctx => ctx.Set<Domain.HealthExpenses.HealthExpense>().IgnoreQueryFilters().SingleAsync(e => e.DocumentId == document));

        Assert.DoesNotContain(PatientCode, createdText, StringComparison.Ordinal);
        Assert.DoesNotContain(PatientCode, await shown.Content.ReadAsStringAsync(), StringComparison.Ordinal);
        Assert.DoesNotContain(PatientCode, await listed.Content.ReadAsStringAsync(), StringComparison.Ordinal);
        Assert.DoesNotContain(PatientCode, stored.PatientFiscalCodeProtected, StringComparison.Ordinal);
        Assert.Equal("RC-7", expense.GetProperty("document_number").GetString());
        Assert.Equal(100m, expense.GetProperty("amount").GetDecimal());
        Assert.Equal("pending", expense.GetProperty("transmission_status").GetString());
        Assert.Equal("unverified_data_layer", export.GetProperty("format_status").GetString());
        var row = export.GetProperty("rows")[0];
        Assert.Equal(PatientCode, row.GetProperty("cfCittadino").GetString());
        Assert.Equal("100.00", row.GetProperty("importo").GetString());
        Assert.Equal("D", row.GetProperty("tipoDocumento").GetString());
        Assert.Equal("SI", row.GetProperty("pagamentoTracciato").GetString());
        Assert.Equal("N4", row.GetProperty("naturaIVA").GetString());
        Assert.Equal("1", row.GetProperty("dispositivo").GetString());
        Assert.Equal("text/csv", csv.Content.Headers.ContentType?.MediaType);
        Assert.Equal("unverified_data_layer", csv.Headers.GetValues("X-Format-Status").Single());
        Assert.Contains("\"pIva\";\"dataEmissione\"", csvText, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Flag_RefusesInvalidData_AndASecondFlag()
    {
        var world = await factory.SeedInvoicingWorldAsync("StsRules");
        using var client = await EnabledClientAsync(world.OwnerEmail);
        var document = await AddDocumentAsync(world.Tenant, "RC-2", 50m);

        using var empty = await client.PostJsonAsync($"{Root}/expenses", new { });
        using var invalid = await client.PostJsonAsync($"{Root}/expenses", new { document_type = "quote", document_id = "x", expense_type = "ZZ", expense_flag = "3", payment_date = "2026-03-01", amount = 100000, tax_rate = 22, vat_nature = "N4", device_number = "abcd", patient_fiscal_code = "short", payment_traceable = true });
        using var early = await client.PostJsonAsync($"{Root}/expenses", Flag(document, paymentDate: "2026-02-01"));
        using var unknown = await client.PostJsonAsync($"{Root}/expenses", Flag(Guid.NewGuid()));
        using var first = await client.PostJsonAsync($"{Root}/expenses", Flag(document));
        using var second = await client.PostJsonAsync($"{Root}/expenses", Flag(document));
        var invalidBody = await invalid.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        foreach (var field in new[] { "document_type", "document_id", "expense_type", "expense_flag", "amount", "tax_rate", "device_number", "patient_fiscal_code" })
        {
            Assert.True(invalidBody.HasError(field), field);
        }

        Assert.Equal("tessera_sanitaria_payment_before_issue", (await early.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, second.StatusCode);
    }

    [Fact]
    public async Task Summary_TotalsTheYear_AndOppositionDropsTheCode()
    {
        var world = await factory.SeedInvoicingWorldAsync("StsSummary");
        using var client = await EnabledClientAsync(world.OwnerEmail);
        var visit = await AddDocumentAsync(world.Tenant, "RC-1", 100m);
        var control = await AddDocumentAsync(world.Tenant, "RC-2", 99.99m);
        _ = await DataAsync(await client.PostJsonAsync($"{Root}/expenses", Flag(visit)), HttpStatusCode.Created);
        var opposed = await DataAsync(await client.PostJsonAsync($"{Root}/expenses", new { document_type = "commercial_document", document_id = control, expense_type = "CT", payment_date = "2026-02-01", is_advance_payment = true, patient_opposition = true, patient_fiscal_code = PatientCode, payment_traceable = false }), HttpStatusCode.Created);

        var summary = await DataAsync(await client.GetAtAsync($"{Root}/summary?year=2026"));
        var empty = await DataAsync(await client.GetAtAsync($"{Root}/summary?year=2025"));
        var rows = (await DataAsync(await client.GetAtAsync($"{Root}/export?year=2026"))).GetProperty("rows");
        var filtered = await DataAsync(await client.GetAtAsync($"{Root}/expenses?filter[transmission_status][]=opposed&sort_by=amount"));
        using var noYear = await client.GetAtAsync($"{Root}/summary");
        using var badFormat = await client.GetAtAsync($"{Root}/export?year=2013&format=xml");
        using var badPage = await client.GetAtAsync($"{Root}/expenses?per_page=101");

        Assert.Equal(2, summary.GetProperty("count").GetInt32());
        Assert.Equal(2, summary.GetProperty("total_expenses").GetInt32());
        Assert.Equal(199.99m, summary.GetProperty("total_amount").GetDecimal());
        Assert.Equal(100m, summary.GetProperty("total_traceable_amount").GetDecimal());
        Assert.Equal(1, summary.GetProperty("total_opposed").GetInt32());
        Assert.Equal(1, summary.GetProperty("total_pending").GetInt32());
        Assert.Equal("CT", summary.GetProperty("by_expense_type")[0].GetProperty("expense_type").GetString());
        Assert.Equal(0, empty.GetProperty("count").GetInt32());
        Assert.Equal(string.Empty, rows[0].GetProperty("cfCittadino").GetString());
        Assert.Equal("1", rows[0].GetProperty("flagOpposizione").GetString());
        Assert.Equal("1", rows[0].GetProperty("flagPagamentoAnticipato").GetString());
        Assert.Equal(1, filtered.GetArrayLength());
        Assert.Equal(opposed.GetProperty("id").GetString(), filtered[0].GetProperty("id").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noYear.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badFormat.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badPage.StatusCode);
    }

    [Fact]
    public async Task Delete_ErasesThePatientCode_AndAllowsANewFlag()
    {
        var world = await factory.SeedInvoicingWorldAsync("StsDelete");
        using var client = await EnabledClientAsync(world.OwnerEmail);
        var document = await AddDocumentAsync(world.Tenant, "RC-9", 10m);
        var created = await DataAsync(await client.PostJsonAsync($"{Root}/expenses", Flag(document)), HttpStatusCode.Created);
        var id = created.GetProperty("id").GetString();

        using var removed = await client.DeleteAtAsync($"{Root}/expenses/{id}");
        using var gone = await client.GetAtAsync($"{Root}/expenses/{id}");
        using var again = await client.DeleteAtAsync($"{Root}/expenses/{id}");
        var stored = await factory.InGlobalScopeAsync(ctx => ctx.Set<Domain.HealthExpenses.HealthExpense>().IgnoreQueryFilters().SingleAsync(e => e.DocumentId == document));
        using var flaggedAgain = await client.PostJsonAsync($"{Root}/expenses", Flag(document));

        Assert.Equal(HttpStatusCode.OK, removed.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);
        Assert.NotNull(stored.DeletedAt);
        Assert.Null(stored.PatientFiscalCodeProtected);
        Assert.Equal(HttpStatusCode.Created, flaggedAgain.StatusCode);
    }

    [Fact]
    public async Task OtherTenants_AndRolesOutsideTheModule_StayOut()
    {
        var world = await factory.SeedInvoicingWorldAsync("StsTenant");
        var other = await factory.SeedInvoicingWorldAsync("StsOther");
        using var client = await EnabledClientAsync(world.OwnerEmail);
        using var stranger = await EnabledClientAsync(other.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var readOnly = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var document = await AddDocumentAsync(world.Tenant, "RC-3", 10m);
        var created = await DataAsync(await client.PostJsonAsync($"{Root}/expenses", Flag(document)), HttpStatusCode.Created);
        var id = created.GetProperty("id").GetString();

        using var foreignDocument = await stranger.PostJsonAsync($"{Root}/expenses", Flag(document));
        using var foreignShow = await stranger.GetAtAsync($"{Root}/expenses/{id}");
        using var foreignDelete = await stranger.DeleteAtAsync($"{Root}/expenses/{id}");
        var foreignRows = (await DataAsync(await stranger.GetAtAsync($"{Root}/export?year=2026"))).GetProperty("rows");
        using var memberList = await member.GetAtAsync($"{Root}/expenses");
        using var memberWrite = await member.PutJsonAsync($"{Root}/settings", new { is_enabled = true });
        using var readerExport = await readOnly.GetAtAsync($"{Root}/export?year=2026");
        using var readerStore = await readOnly.PostJsonAsync($"{Root}/expenses", Flag(document));

        Assert.Equal(HttpStatusCode.NotFound, foreignDocument.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignShow.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignDelete.StatusCode);
        Assert.Equal(0, foreignRows.GetArrayLength());
        Assert.Equal(HttpStatusCode.Forbidden, memberList.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, memberWrite.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerExport.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerStore.StatusCode);
    }

    [Fact]
    public async Task Flag_CopiesAnInvoice()
    {
        var world = await factory.SeedInvoicingWorldAsync("StsInvoice");
        using var client = await EnabledClientAsync(world.OwnerEmail);
        var contact = await factory.AddItalianContactAsync(world.Tenant);
        var invoice = await factory.AddInvoiceAsync(world.Tenant, contact, "INV-STS-1");

        var expense = await DataAsync(await client.PostJsonAsync($"{Root}/expenses", new { document_type = "invoice", document_id = invoice, expense_type = "SP", payment_date = "2026-03-02", amount = 12.345, tax_rate = 22, patient_fiscal_code = PatientCode, payment_traceable = true }), HttpStatusCode.Created);

        Assert.Equal("F", expense.GetProperty("document_kind").GetString());
        Assert.Equal("INV-STS-1", expense.GetProperty("document_number").GetString());
        Assert.Equal(12.35m, expense.GetProperty("amount").GetDecimal());
    }

    private static object Flag(Guid documentId, string paymentDate = "2026-03-02") => new
    {
        document_type = "commercial_document",
        document_id = documentId,
        expense_type = "SR",
        payment_date = paymentDate,
        patient_fiscal_code = PatientCode,
        payment_traceable = true,
        vat_nature = "N4",
    };

    private static async Task<JsonElement> DataAsync(HttpResponseMessage response, HttpStatusCode expected = HttpStatusCode.OK)
    {
        Assert.Equal(expected, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data");
    }

    private async Task<HttpClient> EnabledClientAsync(string email)
    {
        var client = await factory.CreateBearerClientAsync(email);
        _ = await DataAsync(await client.PutJsonAsync($"{Root}/settings", new { is_enabled = true }));
        return client;
    }

    private Task<Guid> AddDocumentAsync(Guid tenantId, string number, decimal gross) =>
        factory.InGlobalScopeAsync(async ctx =>
        {
            var document = new CommercialDocument(CommercialDocument.SaleType, 2026, 1, number, new DateOnly(2026, 3, 1));
            document.AssignTenant(tenantId);
            document.SetTotals(gross, 0m, gross);
            _ = ctx.CommercialDocuments.Add(document);
            _ = await ctx.SaveChangesAsync();
            return document.Id;
        });
}
