// <copyright file="TreasuryF24Tests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Net;
using System.Security.Cryptography;
using System.Text.Json;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Treasury;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The Modello F24: the draft, validation, telematic file, payment and printable summary of a delegation, the formal checks, the calendar,
/// the codes, the prefill, the ravvedimento and the credit register.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class TreasuryF24Tests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string F24 = "/api/v1/treasury/f24";
    private const string Delegations = F24 + "/delegations";
    private const string Fiscal = "RSSMRA80A01H501U";

    private static DateOnly PaymentDate => DateOnly.FromDateTime(DateTime.UtcNow).AddDays(30);

    [Fact]
    public async Task Delegation_GoesFromDraftToPaid()
    {
        var world = await factory.SeedPurchasesWorldAsync("TrF24Flow");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var created = await client.PostAsJsonAsync(Delegations, Form([Line("erario", "1040", 100.5m, year: "2026"), Line("erario", "6001", 0m, credit: 0.5m, year: "2025")]));
        var draft = (await created.ReadJsonAsync()).GetProperty("data");
        var path = $"{Delegations}/{draft.Id()}";
        using var early = await client.GetAtAsync(path + "/download");
        using var unpaid = await client.PostEmptyAsync(path + "/mark-paid");
        using var updated = await client.PutAtAsync(path, Form([Line("erario", "1040", 200m, year: "2026")], name: " Bianchi "));
        using var validated = await client.PostEmptyAsync(path + "/validate");
        using var generated = await client.PostEmptyAsync(path + "/generate");
        using var again = await client.PostEmptyAsync(path + "/generate");
        using var download = await client.GetAtAsync(path + "/download");
        using var shown = await client.GetAtAsync(path);
        using var list = await client.GetAtAsync(Delegations + "?status=generated");
        using var locked = await client.PutAtAsync(path, Form([Line("erario", "1040", 1m, year: "2026")]));
        using var kept = await client.DeleteAtAsync(path);
        using var paid = await client.PostEmptyAsync(path + "/mark-paid");
        using var pdf = await client.GetAtAsync(path + "/pdf");

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal(("draft", 100.5m, 0.5m, 100m), (Text(draft, "status"), Number(draft, "total_debit"), Number(draft, "total_credit"), Number(draft, "total_payable")));
        Assert.Equal((HttpStatusCode.UnprocessableEntity, HttpStatusCode.UnprocessableEntity), (early.StatusCode, unpaid.StatusCode));
        var changed = (await updated.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(("Bianchi", 200m), (Text(changed, "taxpayer_name"), Number(changed, "total_payable")));
        Assert.Single(changed.GetProperty("lines").EnumerateArray());
        var result = (await validated.ReadJsonAsync()).GetProperty("data");
        Assert.True(result.GetProperty("valid").GetBoolean());
        Assert.Equal("validated", Text(result.GetProperty("delegation"), "status"));
        var file = (await generated.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("generated", Text(file, "status"));
        Assert.Equal(Text(file, "file_hash"), Text((await again.ReadJsonAsync()).GetProperty("data"), "file_hash"));
        var bytes = await download.Content.ReadAsByteArrayAsync();
        Assert.Equal(Text(file, "file_hash"), Convert.ToHexStringLower(SHA256.HashData(bytes)));
        Assert.Equal(Text(file, "file_hash"), download.Headers.GetValues("X-Content-SHA256").Single());
        Assert.Single((await shown.ReadJsonAsync()).GetProperty("data").GetProperty("lines").EnumerateArray());
        var listed = Assert.Single((await list.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.True(!listed.TryGetProperty("lines", out var lines) || lines.ValueKind == JsonValueKind.Null);
        Assert.Equal((HttpStatusCode.UnprocessableEntity, HttpStatusCode.UnprocessableEntity), (locked.StatusCode, kept.StatusCode));
        Assert.Equal("paid", Text((await paid.ReadJsonAsync()).GetProperty("data"), "status"));
        Assert.Equal("application/pdf", pdf.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task Problems_AreListedByValidateAndRefuseTheFile()
    {
        var world = await factory.SeedPurchasesWorldAsync("TrF24Bad");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await CreateAsync(client, Form([Line("erario", "9999", 10m)], fiscal: "AAAAAAAAAAA"));

        using var validated = await client.PostEmptyAsync($"{Delegations}/{id}/validate");
        using var generated = await client.PostEmptyAsync($"{Delegations}/{id}/generate");
        using var deleted = await client.DeleteAtAsync($"{Delegations}/{id}");
        using var gone = await client.GetAtAsync($"{Delegations}/{id}");

        var result = (await validated.ReadJsonAsync()).GetProperty("data");
        Assert.False(result.GetProperty("valid").GetBoolean());
        Assert.Contains(result.GetProperty("issues").EnumerateArray(), i => string.Equals(Text(i, "code"), "tax_code_unknown", StringComparison.Ordinal) && Text(i, "message")!.Contains("9999", StringComparison.Ordinal));
        (await generated.ReadJsonAsync()).AssertErrors("taxpayer_fiscal_code", "lines.0.tax_code", "lines.0.reference_year");
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
    }

    [Fact]
    public async Task EntratelValidation_ChecksTheCreditsAndTheDebitAccount()
    {
        var world = await factory.SeedPurchasesWorldAsync("TrF24Entratel");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        await AddCreditAsync(world.Tenant, "6002", "2025", available: 1000m, used: 0m);
        await AddCreditAsync(world.Tenant, "6001", "2025", available: 9000m, used: 100m);
        var swiss = await AddBankAsync(world.Tenant, "CH9300762011623852957");
        var badCin = await AddBankAsync(world.Tenant, "IT65A0542811101000000123456");
        var italian = await AddBankAsync(world.Tenant, "IT60X0542811101000000123456");
        object[] lines =
        [
            Line("erario", "1040", 20000m, year: "2026"),
            Line("erario", "6001", 0m, credit: 6000m, year: "2025"),
            Line("erario", "6002", 0m, credit: 2000m, year: "2025"),
            Line("erario", "6003", 0m, credit: 1m, year: "2025"),
            Line("imu", "3918", 0m, credit: 1m, institution: "H501", year: "2025"),
        ];

        var noBank = await CodesAsync(client, Form(lines));
        var foreign = await CodesAsync(client, Form(lines, bank: swiss));
        var cin = await CodesAsync(client, Form(lines, bank: badCin));
        var withVisto = await CodesAsync(client, Form(lines, bank: italian, visto: true));
        var huge = await CodesAsync(client, Form([Line("erario", "1040", 3_000_000m, year: "2026"), Line("erario", "6001", 0m, credit: 2_100_000m, year: "2025")], bank: italian, visto: true));

        Assert.Equal(
            ["section_negative", "credit_exceeds_available", "credit_not_registered", "credit_not_registered", "visto_required", "bank_account_required"],
            noBank);
        Assert.Contains("iban_not_italian", foreign);
        Assert.Contains("cin_invalid", cin);
        Assert.Equal(["section_negative", "credit_exceeds_available", "credit_not_registered", "credit_not_registered"], withVisto);
        Assert.Contains("compensation_ceiling", huge);
    }

    [Fact]
    public async Task Forms_AreRefusedWithTheFieldErrors()
    {
        var world = await factory.SeedPurchasesWorldAsync("TrF24Forms");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var empty = await client.PostAsJsonAsync(Delegations, new { });
        using var invalid = await client.PostAsJsonAsync(Delegations, new
        {
            taxpayer_fiscal_code = "ABC",
            taxpayer_name = new string('n', 61),
            taxpayer_birth_province = "R",
            taxpayer_gender = "X",
            payment_date = PaymentDate.Day(),
            lines = new object[] { new { section = "x", tax_code = new string('1', 13), debit_amount = -1, imu_flags = new { properties_count = 1000 } } },
        });
        using var wrongType = await client.PostAsJsonAsync(Delegations, new { taxpayer_name = 5, payment_date = "soon", lines = "none" });
        using var tooMany = await client.PostAsJsonAsync(Delegations, Form([.. Enumerable.Range(0, 201).Select(_ => Line("erario", "1040", 1m))]));
        using var year = await client.GetAtAsync(F24 + "/deadlines?year=1999");
        using var prefill = await client.GetAtAsync(F24 + "/prefill?year=x&month=13");
        using var late = await client.PostAsJsonAsync(F24 + "/ravvedimento", new { section = "erario", tax_code = "1040", amount = 0, due_date = "2026-02-02", payment_date = "2026-02-01" });

        (await empty.ReadJsonAsync()).AssertErrors("taxpayer_fiscal_code", "taxpayer_name", "payment_date", "lines");
        (await invalid.ReadJsonAsync()).AssertErrors(
            "taxpayer_fiscal_code",
            "taxpayer_name",
            "taxpayer_birth_province",
            "taxpayer_gender",
            "lines.0.section",
            "lines.0.tax_code",
            "lines.0.debit_amount",
            "lines.0.imu_flags.properties_count");
        (await wrongType.ReadJsonAsync()).AssertErrors("taxpayer_name", "payment_date", "lines");
        (await tooMany.ReadJsonAsync()).AssertErrors("lines");
        (await year.ReadJsonAsync()).AssertErrors("year");
        (await prefill.ReadJsonAsync()).AssertErrors("year", "month");
        (await late.ReadJsonAsync()).AssertErrors("amount", "payment_date");
    }

    [Fact]
    public async Task Calendar_Codes_Prefill_Ravvedimento_AndCredits_AreServed()
    {
        var world = await factory.SeedPurchasesWorldAsync("TrF24Read");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        await AddCreditAsync(world.Tenant, "6099", "2025", available: 50m, used: 20m);
        await factory.InGlobalScopeAsync(async ctx =>
        {
            var settlement = new VatSettlement(VatPeriodicities.Monthly, 2026, 1, new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 31), "IT", "EUR", null);
            settlement.ApplyCalculation(new VatSettlementFigures { PayableAmount = 110m }, null);
            settlement.AssignTenant(world.Tenant);
            _ = ctx.Set<VatSettlement>().Add(settlement);
            return await ctx.SaveChangesAsync();
        });
        var paymentDay = new DateOnly(2030, 1, 16);
        _ = await CreateAsync(client, Form([Line("erario", "1040", 1m, year: "2029")], date: paymentDay));

        using var deadlines = await client.GetAtAsync(F24 + "/deadlines?year=2030");
        using var current = await client.GetAtAsync(F24 + "/deadlines");
        using var codes = await client.GetAtAsync(F24 + "/tax-codes?section=inps");
        using var all = await client.GetAtAsync(F24 + "/tax-codes");
        using var prefill = await client.GetAtAsync(F24 + "/prefill?year=2026&month=2");
        using var ravvedimento = await client.PostAsJsonAsync(F24 + "/ravvedimento", new { section = "erario", tax_code = "6001", amount = 1000, due_date = "2026-01-16", payment_date = "2026-01-26" });
        using var credits = await client.GetAtAsync(F24 + "/tax-credits");

        var withholding = (await deadlines.ReadJsonAsync()).GetProperty("data").EnumerateArray().Single(d => string.Equals(Text(d, "key"), "withholding:2029-12", StringComparison.Ordinal));
        Assert.Single(withholding.GetProperty("delegations").EnumerateArray());
        Assert.False(withholding.GetProperty("overdue").GetBoolean());
        Assert.Equal(48, (await current.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(2, (await codes.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(44, (await all.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        var line = Assert.Single((await prefill.ReadJsonAsync()).GetProperty("data").GetProperty("lines").EnumerateArray());
        Assert.Equal(("6001", 110m), (Text(line, "tax_code"), Number(line, "debit_amount")));
        var extra = (await ravvedimento.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(2.5m, Number(extra, "legal_interest_percent"));
        Assert.Equal(2, extra.GetProperty("lines").GetArrayLength());
        var credit = Assert.Single((await credits.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(30m, Number(credit, "remaining_amount"));
    }

    [Fact]
    public async Task Delegations_AreGuardedByModuleAndTenant()
    {
        var world = await factory.SeedPurchasesWorldAsync("TrF24ScopeA");
        var other = await factory.SeedPurchasesWorldAsync("TrF24ScopeB");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var stranger = await factory.CreateBearerClientAsync(other.OwnerEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedTreasuryEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var id = await CreateAsync(owner, Form([Line("erario", "1040", 1m, year: "2026")]));

        using var cross = await stranger.GetAtAsync($"{Delegations}/{id}");
        using var list = await stranger.GetAtAsync(Delegations);
        using var deniedList = await denied.GetAtAsync(Delegations);
        using var readerStore = await reader.PostAsJsonAsync(Delegations, Form([Line("erario", "1040", 1m)]));
        using var readerShow = await reader.GetAtAsync($"{Delegations}/{id}");

        Assert.Equal(HttpStatusCode.NotFound, cross.StatusCode);
        Assert.Equal("treasury_f24_not_found", (await cross.ReadJsonAsync()).RuleCode());
        Assert.Empty((await list.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal((HttpStatusCode.Forbidden, HttpStatusCode.Forbidden, HttpStatusCode.OK), (deniedList.StatusCode, readerStore.StatusCode, readerShow.StatusCode));
    }

    private static string? Text(JsonElement row, string name) => row.GetProperty(name).GetString();

    private static decimal Number(JsonElement row, string name) => row.GetProperty(name).GetDecimal();

    private static async Task<string> CreateAsync(HttpClient client, object form)
    {
        using var response = await client.PostAsJsonAsync(Delegations, form);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Id();
    }

    private static async Task<List<string?>> CodesAsync(HttpClient client, object form)
    {
        var id = await CreateAsync(client, form);
        using var response = await client.PostEmptyAsync($"{Delegations}/{id}/validate?format=entratel");
        return [.. (await response.ReadJsonAsync()).GetProperty("data").GetProperty("issues").EnumerateArray().Select(i => Text(i, "code"))];
    }

    private static object Form(object[] lines, string name = "Rossi", string fiscal = Fiscal, Guid? bank = null, bool visto = false, DateOnly? date = null) => new
    {
        bank_account_id = bank,
        has_compliance_visto = visto,
        taxpayer_fiscal_code = fiscal,
        taxpayer_name = name,
        taxpayer_first_name = "Mario",
        taxpayer_birth_date = "1980-01-01",
        taxpayer_birth_province = "rm",
        taxpayer_gender = "m",
        payment_date = (date ?? PaymentDate).Day(),
        lines,
    };

    [SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The fields of a line.")]
    private static object Line(string section, string code, decimal debit, decimal credit = 0m, string? institution = null, string? year = null) => new
    {
        section,
        tax_code = code,
        institution_code = institution,
        reference_year = year,
        debit_amount = debit,
        credit_amount = credit,
    };

    private Task<int> AddCreditAsync(Guid tenant, string code, string year, decimal available, decimal used) =>
        factory.InGlobalScopeAsync(async ctx =>
        {
            var credit = new F24TaxCredit { TaxCode = code, ReferenceYear = year, AvailableAmount = available, UsedAmount = used };
            credit.AssignTenant(tenant);
            _ = ctx.Set<F24TaxCredit>().Add(credit);
            return await ctx.SaveChangesAsync();
        });

    private Task<Guid> AddBankAsync(Guid tenant, string iban) =>
        factory.InGlobalScopeAsync(async ctx =>
        {
            var account = new BankAccount("Test bank", iban);
            account.AssignTenant(tenant);
            _ = ctx.Set<BankAccount>().Add(account);
            _ = await ctx.SaveChangesAsync();
            return account.Id;
        });
}
