// <copyright file="TreasuryStatementsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The statement imports of the treasury (camt and CSV files) and the saved CSV profiles: the import, the duplicates, the mappings, the
/// profiles, and the refusals.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class TreasuryStatementsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Imports = "/api/v1/treasury/statement-imports";
    private const string Profiles = "/api/v1/treasury/csv-profiles";
    private const string Accounts = "/api/v1/treasury/bank-accounts";
    private const string Iban = BankingTestSupport.Iban;
    private const string Csv = "Date;Amount;Text;Ref\r\n10/03/2026;100,50;Salary;R1\r\n11/03/2026;-20,00;Fee;R2\r\n";

    private static readonly (string Field, string Value)[] Columns = [("csv[columns][booking_date]", "Date"), ("csv[columns][amount]", "Amount"), ("csv[columns][description]", "Text"), ("csv[columns][entry_reference]", "Ref")];

    [Fact]
    public async Task Import_StoresACamtStatement_AndReportsTheDuplicatesOfTheSecondUpload()
    {
        var world = await factory.SeedPurchasesWorldAsync("TrStmtCamt");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        await OpenBankAsync(client);
        var xml = BankingTestSupport.BuildCamt(Iban, CamtEntry.Credit(50m, "Customer payment"), CamtEntry.Debit(10m, "Bank charges"));

        using var first = await Upload(client, xml, "statement.xml", ("format", "camt053"), ("auto_reconcile", "false"));
        // The same file is refused as it is: the second upload is another file that carries the same movements
        using var second = await Upload(client, xml + "<!-- sent again -->", "statement.xml", ("format", "auto"));
        var data = (await first.ReadJsonAsync()).GetProperty("data");
        var repeated = (await second.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal((Iban, 2, 2, 0), (data.GetProperty("account_iban").GetString(), data.GetProperty("entries").GetInt32(), data.GetProperty("stored").GetInt32(), data.GetProperty("duplicates").GetInt32()));
        Assert.Equal(HttpStatusCode.Created, second.StatusCode);
        Assert.Equal(0, repeated.GetProperty("stored").GetInt32());
    }

    [Fact]
    public async Task Import_ReadsACsvStatement_WithAnInlineMappingOrASavedProfile()
    {
        var world = await factory.SeedPurchasesWorldAsync("TrStmtCsv");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        await OpenBankAsync(client);
        var inline = new List<(string, string)> { ("format", "csv"), ("csv[account_iban]", Iban), ("csv[currency]", "EUR"), ("csv[delimiter]", ";"), ("csv[has_header]", "true"), ("csv[date_format]", "d/m/Y"), ("csv[decimal_separator]", ","), ("csv[thousands_separator]", ".") };
        inline.AddRange(Columns);
        using var saved = await client.PostAsJsonAsync(Profiles, new { name = "My bank", account_iban = Iban, currency = "EUR", delimiter = ";", has_header = true, date_format = "d/m/Y", decimal_separator = ",", thousands_separator = ".", columns = new { booking_date = "Date", amount = "Amount", description = "Text", entry_reference = "Ref" } });
        var profile = (await saved.ReadJsonAsync()).GetProperty("data").Id();
        var other = Csv.Replace("R1", "R3", StringComparison.Ordinal).Replace("R2", "R4", StringComparison.Ordinal);

        using var mapped = await Upload(client, Csv, "export.csv", [.. inline]);
        using var fromProfile = await Upload(client, other, "export.csv", ("format", "csv"), ("csv_profile_id", profile));
        var data = (await mapped.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.Created, mapped.StatusCode);
        Assert.Equal(("csv", 2, 2), (data.GetProperty("format").GetString(), data.GetProperty("entries").GetInt32(), data.GetProperty("stored").GetInt32()));
        Assert.Equal(HttpStatusCode.Created, fromProfile.StatusCode);
        Assert.Equal(2, (await fromProfile.ReadJsonAsync()).GetProperty("data").GetProperty("stored").GetInt32());
    }

    [Fact]
    public async Task Import_RefusesBadFilesMappingsAndFormats_AndTheGuards()
    {
        var world = await factory.SeedPurchasesWorldAsync("TrStmtBad");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedTreasuryEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        await OpenBankAsync(client);
        var xml = BankingTestSupport.BuildCamt(Iban, CamtEntry.Credit(5m, "x"));
        var mapping = new List<(string, string)> { ("format", "csv"), ("csv[account_iban]", Iban) };
        mapping.AddRange(Columns);

        using var none = await client.PostAsync(Imports, new MultipartFormDataContent().Readable());
        using var extension = await Upload(client, xml, "statement.pdf");
        using var format = await Upload(client, xml, "statement.xml", ("format", "zip"));
        using var cbi = await Upload(client, "CBI FLAT FILE", "statement.cbi", ("format", "cbi"));
        using var broken = await Upload(client, "<broken", "statement.xml");
        using var noMapping = await Upload(client, Csv, "export.csv", ("format", "csv"));
        using var badProfile = await Upload(client, Csv, "export.csv", ("format", "csv"), ("csv_profile_id", "nope"));
        using var unknownProfile = await Upload(client, Csv, "export.csv", ("format", "csv"), ("csv_profile_id", Guid.NewGuid().ToString()));
        using var badFields = await Upload(client, Csv, "export.csv", ("format", "csv"), ("csv[account_iban]", Iban), ("csv[currency]", "EURO"), ("csv[delimiter]", ";;"), ("csv[has_header]", "maybe"), ("csv[date_format]", new string('d', 31)), ("csv[decimal_separator]", ",,"), ("csv[thousands_separator]", ".."), ("csv[columns][booking_date]", "Date"));
        using var emptyFile = await Upload(client, "   ", "export.csv", [.. mapping]);
        using var missingColumn = await Upload(client, "Other;Cols\r\n1;2\r\n", "export.csv", [.. mapping]);
        using var badRow = await Upload(client, "Date;Amount;Text;Ref\r\nnot-a-date;1,00;x;R9\r\n", "export.csv", [.. mapping]);
        using var noRows = await Upload(client, "Date;Amount;Text;Ref\r\n", "export.csv", [.. mapping]);
        using var unknownAccount = await Upload(client, Csv, "export.csv", ("format", "csv"), ("csv[account_iban]", "DE89370400440532013000"), Columns[0], Columns[1]);
        using var deniedImport = await Upload(denied, xml, "statement.xml");
        using var readerImport = await Upload(reader, xml, "statement.xml");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, none.StatusCode);
        (await none.ReadJsonAsync()).AssertErrors("file");
        (await extension.ReadJsonAsync()).AssertErrors("file");
        (await format.ReadJsonAsync()).AssertErrors("format");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, cbi.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, broken.StatusCode);
        (await noMapping.ReadJsonAsync()).AssertErrors("csv.account_iban", "csv.columns");
        (await badProfile.ReadJsonAsync()).AssertErrors("csv_profile_id");
        Assert.Equal(HttpStatusCode.NotFound, unknownProfile.StatusCode);
        (await badFields.ReadJsonAsync()).AssertErrors("csv.currency", "csv.delimiter", "csv.has_header", "csv.date_format", "csv.decimal_separator", "csv.thousands_separator");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, emptyFile.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, missingColumn.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badRow.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noRows.StatusCode);
        // A statement of an IBAN with no registered bank account is stored all the same, as in the Banking module
        Assert.Equal(HttpStatusCode.Created, unknownAccount.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedImport.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerImport.StatusCode);
    }

    [Fact]
    public async Task CsvProfiles_AreSavedListedAndDeleted_PerTenant()
    {
        var world = await factory.SeedPurchasesWorldAsync("TrCsvProfiles");
        var other = await factory.SeedPurchasesWorldAsync("TrCsvProfilesOther");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var foreign = await factory.CreateBearerClientAsync(other.OwnerEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedTreasuryEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var body = new { name = "Bank B", currency = "CHF", delimiter = ",", has_header = false, date_format = "Y-m-d", decimal_separator = ".", columns = new { booking_date = "0", amount = "1" } };

        using var created = await client.PostAsJsonAsync(Profiles, body);
        using var taken = await client.PostAsJsonAsync(Profiles, body);
        using var otherTenant = await foreign.PostAsJsonAsync(Profiles, body);
        using var list = await client.GetAtAsync(Profiles);
        using var foreignList = await foreign.GetAtAsync(Profiles);
        var data = (await created.ReadJsonAsync()).GetProperty("data");
        using var empty = await client.PostAsJsonAsync(Profiles, new { });
        using var invalid = await client.PostAsJsonAsync(Profiles, new { name = new string('n', 121), account_iban = new string('A', 35), currency = "EURO", delimiter = ";;", has_header = true, date_format = "d/m/Y", decimal_separator = ",", thousands_separator = "..", columns = new { amount = "1" } });
        using var wrongType = await client.PostAsJsonAsync(Profiles, new { name = 1, currency = 2, delimiter = 3, has_header = "yes", date_format = 4, decimal_separator = 5, columns = "x" });
        using var crossDelete = await foreign.DeleteAsync($"{Profiles}/{data.Id()}");
        using var deniedList = await denied.GetAtAsync(Profiles);
        using var readerWrite = await reader.PostAsJsonAsync(Profiles, body);
        using var readerList = await reader.GetAtAsync(Profiles);
        using var deleted = await client.DeleteAsync($"{Profiles}/{data.Id()}");
        using var deletedTwice = await client.DeleteAsync($"{Profiles}/{data.Id()}");
        using var after = await client.GetAtAsync(Profiles);

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal(("Bank B", "CHF", ",", false, "Y-m-d", "."), (data.GetProperty("name").GetString(), data.GetProperty("currency").GetString(), data.GetProperty("delimiter").GetString(), data.GetProperty("has_header").GetBoolean(), data.GetProperty("date_format").GetString(), data.GetProperty("decimal_separator").GetString()));
        Assert.Equal("1", data.GetProperty("columns").GetProperty("amount").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, taken.StatusCode);
        (await taken.ReadJsonAsync()).AssertErrors("name");
        Assert.Equal(HttpStatusCode.Created, otherTenant.StatusCode);
        Assert.Single((await list.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Single((await foreignList.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        (await empty.ReadJsonAsync()).AssertErrors("name", "currency", "delimiter", "has_header", "date_format", "decimal_separator", "columns");
        (await invalid.ReadJsonAsync()).AssertErrors("name", "account_iban", "currency", "delimiter", "thousands_separator", "columns.booking_date");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongType.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, crossDelete.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedList.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerWrite.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readerList.StatusCode);
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, deletedTwice.StatusCode);
        Assert.Empty((await after.ReadJsonAsync()).GetProperty("data").EnumerateArray());
    }

    private static Task<HttpResponseMessage> Upload(HttpClient client, string content, string fileName, params (string Name, string Value)[] fields)
    {
        var form = new MultipartFormDataContent { { new ByteArrayContent(Encoding.UTF8.GetBytes(content)), "file", fileName } };
        foreach (var (name, value) in fields)
        {
            form.Add(new StringContent(value), name);
        }

        return client.PostAsync(Imports, form);
    }

    private static async Task OpenBankAsync(HttpClient client)
    {
        using var response = await client.PostAsJsonAsync(Accounts, new { bank_name = "Bank", iban = Iban, currency = "EUR" });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }
}
