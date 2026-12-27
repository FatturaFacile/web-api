// <copyright file="BankingTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Xml.Linq;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Ledger;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Helpers of the banking tests: the routes, the camt.053 builder, the statement uploads and the seeding of bank accounts.
/// </summary>
public static class BankingTestSupport
{
    public const string StatementsRoot = "/api/v1/banking/statements";

    public const string ReconciliationRoot = "/api/v1/banking/reconciliation";

    public const string RulesRoot = "/api/v1/banking/reconciliation-rules";

    public const string Iso20022Root = "/api/v1/banking/iso20022";

    public const string Iban = "CH9300762011623852957";

    /// <summary>
    /// Builds a camt.053 statement of the account with the given entries.
    /// </summary>
    /// <param name="iban">The IBAN of the account.</param>
    /// <param name="entries">The entries.</param>
    /// <returns>The XML.</returns>
    public static string BuildCamt(string iban, params CamtEntry[] entries)
    {
        ArgumentNullException.ThrowIfNull(entries);
        XNamespace ns = "urn:iso:std:iso:20022:tech:xsd:camt.053.001.08";
        var statement = new XElement(
            ns + "Stmt",
            new XElement(ns + "Acct", new XElement(ns + "Id", new XElement(ns + "IBAN", iban)), new XElement(ns + "Ccy", "EUR")),
            Balance(ns, "OPBD", "100.00", null),
            Balance(ns, "CLBD", "150.00", "2026-03-10"),
            entries.Select(entry => ToElement(ns, entry)));
        var document = new XDocument(
            new XDeclaration("1.0", "UTF-8", null),
            new XElement(ns + "Document", new XElement(ns + "BkToCstmrStmt", statement)));
        return document.Declaration + Environment.NewLine + document.Root;
    }

    /// <summary>
    /// Uploads a statement file to the given route.
    /// </summary>
    /// <param name="client">The client.</param>
    /// <param name="path">The route.</param>
    /// <param name="content">The file content.</param>
    /// <param name="fileName">The file name.</param>
    /// <param name="autoReconcile">The optional auto reconcile flag.</param>
    /// <param name="idempotencyKey">The optional idempotency key.</param>
    /// <returns>The response.</returns>
    public static Task<HttpResponseMessage> UploadStatementAsync(this HttpClient client, string path, string content, string fileName = "statement.xml", string? autoReconcile = null, string? idempotencyKey = null)
    {
        ArgumentNullException.ThrowIfNull(client);
        var form = new MultipartFormDataContent();
        var file = new ByteArrayContent(Encoding.UTF8.GetBytes(content));
        file.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/xml");
        form.Add(file, "file", fileName);
        if (autoReconcile is not null)
        {
            form.Add(new StringContent(autoReconcile), "auto_reconcile");
        }

        var request = new HttpRequestMessage(HttpMethod.Post, path) { Content = form };
        if (idempotencyKey is not null)
        {
            request.Headers.Add("Idempotency-Key", idempotencyKey);
        }

        return client.SendAsync(request);
    }

    /// <summary>
    /// Imports a statement through the banking route and returns the created statement.
    /// </summary>
    /// <param name="client">The client.</param>
    /// <param name="xml">The statement.</param>
    /// <param name="autoReconcile">The optional auto reconcile flag.</param>
    /// <returns>The created statement.</returns>
    public static Task<JsonElement> ImportStatementAsync(this HttpClient client, string xml, string? autoReconcile = null)
    {
        ArgumentNullException.ThrowIfNull(client);
        return ImportStatementCoreAsync(client, xml, autoReconcile);
    }

    /// <summary>
    /// Gets the identifier of the line at the given position of a statement.
    /// </summary>
    /// <param name="statement">The statement.</param>
    /// <param name="index">The zero based position.</param>
    /// <returns>The line identifier.</returns>
    public static string StatementLineId(this JsonElement statement, int index = 0) =>
        statement.GetProperty("lines").EnumerateArray().ElementAt(index).Id();

    /// <summary>
    /// Sends a PATCH request with a JSON body.
    /// </summary>
    /// <param name="client">The client.</param>
    /// <param name="path">The route.</param>
    /// <param name="body">The body.</param>
    /// <returns>The response.</returns>
    public static Task<HttpResponseMessage> PatchJsonAsync(this HttpClient client, string path, object body)
    {
        ArgumentNullException.ThrowIfNull(client);
        return client.PatchAsync(new Uri(path, UriKind.Relative), JsonContent.Create(body));
    }

    /// <summary>
    /// Seeds a bank account of the tenant.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="ledgerAccountId">The linked ledger account, if any.</param>
    /// <param name="iban">The IBAN.</param>
    /// <param name="isDefault">Whether the account is the default one.</param>
    /// <returns>The bank account identifier.</returns>
    public static Task<Guid> AddBankAccountAsync(this ApiFactory factory, Guid tenantId, Guid? ledgerAccountId, string iban = Iban, bool isDefault = true)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var account = new BankAccount("Test bank", iban);
            account.AssignTenant(tenantId);
            account.Configure("EUR", ledgerAccountId, isDefault, isActive: true);
            _ = ctx.Set<BankAccount>().Add(account);
            _ = await ctx.SaveChangesAsync();
            return account.Id;
        });
    }

    /// <summary>
    /// Seeds the posting ledger of the tenant and a default bank account linked to its bank ledger account.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <returns>The ledger accounts by role.</returns>
    public static Task<IReadOnlyDictionary<string, Guid>> SeedBankingLedgerAsync(this ApiFactory factory, Guid tenantId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return SeedBankingLedgerCoreAsync(factory, tenantId);
    }

    /// <summary>
    /// Counts the journal entries of the tenant posted for a source type.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="sourceType">The source type.</param>
    /// <returns>The number of entries.</returns>
    public static Task<int> CountEntriesAsync(this ApiFactory factory, Guid tenantId, string sourceType)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(ctx =>
            ctx.Set<JournalEntry>().IgnoreQueryFilters().CountAsync(e => e.TenantId == tenantId && e.SourceDocumentType == sourceType));
    }

    /// <summary>
    /// Sums the debits minus the credits posted on a ledger account.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="accountId">The ledger account.</param>
    /// <returns>The net debit.</returns>
    public static Task<decimal> NetDebitAsync(this ApiFactory factory, Guid accountId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var lines = await ctx.Set<JournalLine>().IgnoreQueryFilters().Where(l => l.AccountId == accountId).ToListAsync();
            return lines.Sum(l => l.DebitAmount - l.CreditAmount);
        });
    }

    private static async Task<JsonElement> ImportStatementCoreAsync(HttpClient client, string xml, string? autoReconcile)
    {
        using var response = await client.UploadStatementAsync(StatementsRoot + "/import", xml, autoReconcile: autoReconcile);
        var json = await response.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return json.GetProperty("data").Clone();
    }

    private static async Task<IReadOnlyDictionary<string, Guid>> SeedBankingLedgerCoreAsync(ApiFactory factory, Guid tenantId)
    {
        // Some worlds open the ledger already: seeding it twice would duplicate the account codes.
        var opened = await factory.InGlobalScopeAsync(ctx => ctx.Set<LedgerAccount>().IgnoreQueryFilters().AnyAsync(a => a.TenantId == tenantId && a.AccountCode == "1010"));
        var accounts = opened ? await factory.PostingAccountsAsync(tenantId) : await factory.SeedPostingLedgerAsync(tenantId);
        _ = await factory.AddBankAccountAsync(tenantId, accounts["bank"]);
        return accounts;
    }

    private static XElement Balance(XNamespace ns, string code, string amount, string? date) =>
        new(
            ns + "Bal",
            new XElement(ns + "Tp", new XElement(ns + "CdOrPrtry", new XElement(ns + "Cd", code))),
            new XElement(ns + "Amt", new XAttribute("Ccy", "EUR"), amount),
            new XElement(ns + "CdtDbtInd", "CRDT"),
            date is null ? null : new XElement(ns + "Dt", new XElement(ns + "Dt", date)));

    private static XElement ToElement(XNamespace ns, CamtEntry entry) =>
        new(
            ns + "Ntry",
            new XElement(ns + "Amt", new XAttribute("Ccy", entry.Currency), entry.Amount.ToString("0.00", CultureInfo.InvariantCulture)),
            new XElement(ns + "CdtDbtInd", entry.Indicator),
            new XElement(ns + "BookgDt", new XElement(ns + "Dt", "2026-03-10")),
            new XElement(ns + "AcctSvcrRef", entry.Reference),
            new XElement(
                ns + "NtryDtls",
                new XElement(
                    ns + "TxDtls",
                    new XElement(ns + "RltdPties", new XElement(ns + "Dbtr", new XElement(ns + "Nm", "Acme Customer"))),
                    new XElement(ns + "RmtInf", new XElement(ns + "Ustrd", entry.Remittance)))));
}
