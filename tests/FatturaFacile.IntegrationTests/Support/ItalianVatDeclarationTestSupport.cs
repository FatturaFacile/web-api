// <copyright file="ItalianVatDeclarationTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.Json;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Seeds the ledger data the LIPE and annual VAT endpoints read. The settlements and journals are written directly: they
/// are the output of the general ledger, which has its own tests.
/// </summary>
public static class ItalianVatDeclarationTestSupport
{
    /// <summary>The LIPE route.</summary>
    public const string LipeRoot = "/api/v1/italian-vat/lipe";

    /// <summary>The annual VAT route.</summary>
    public const string AnnualRoot = "/api/v1/italian-vat/annual-vat";

    /// <summary>The pro-rata route.</summary>
    public const string ProRataRoot = "/api/v1/italian-vat/pro-rata";

    /// <summary>Seeds the world.</summary>
    /// <param name="factory">The factory.</param>
    /// <param name="label">A unique label.</param>
    /// <returns>The world.</returns>
    public static async Task<ItalianVatDeclarationWorld> SeedDeclarationWorldAsync(this ApiFactory factory, string label)
    {
        var vat = await factory.SeedItalianVatWorldAsync(label);
        await factory.SetTenantAsync(vat.Tenant, "IT", fiscalCode: null, "IT12345678903");
        var erario = await vat.Client.CreateAccountAsync("2210", type: "liability");
        var other = await vat.Client.CreateAccountAsync("2200", type: "liability");
        var year = await vat.Client.CreateFiscalYearAsync(2025);
        var period = await vat.Client.CreateFiscalPeriodAsync(year.Id(), 2025, 1);
        return new ItalianVatDeclarationWorld(vat, Parse(erario.Id()), Parse(other.Id()), Parse(period.Id()));
    }

    /// <summary>Adds posted monthly settlements, each with its journal on the Erario account.</summary>
    /// <param name="factory">The factory.</param>
    /// <param name="world">The world.</param>
    /// <param name="first">The first month.</param>
    /// <param name="last">The last month.</param>
    /// <returns>The task.</returns>
    public static Task AddMonthlySettlementsAsync(this ApiFactory factory, ItalianVatDeclarationWorld world, int first, int last) =>
        factory.InGlobalScopeAsync(async ctx =>
        {
            for (var month = first; month <= last; month++)
            {
                var from = new DateOnly(2025, month, 1);
                var to = from.AddMonths(1).AddDays(-1);
                var settlement = new VatSettlement("monthly", 2025, month, from, to, "IT", "EUR", null);
                settlement.AssignTenant(world.Vat.Tenant);
                settlement.ApplyCalculation(
                    new VatSettlementFigures { OutputVat = 220m, InputVat = 110m, PayableAmount = 110m, TaxableTurnover = 1000m, PassiveOperations = 500m },
                    null);
                var journal = new JournalEntry(world.Period, "VAT-" + month.ToString(CultureInfo.InvariantCulture), to, to, "VAT", "statutory", "general");
                journal.AssignTenant(world.Vat.Tenant);
                journal.Post(DateTime.UtcNow, null);
                var credit = new JournalLine(journal.Id, to, 1, world.Erario, "VAT", 0m, 110m, "EUR", 1m, null, null);
                var debit = new JournalLine(journal.Id, to, 2, world.Other, "VAT", 110m, 0m, "EUR", 1m, null, null);
                credit.AssignTenant(world.Vat.Tenant);
                debit.AssignTenant(world.Vat.Tenant);
                ctx.AddRange(journal, credit, debit);
                settlement.MarkPosted(journal.Id, DateTime.UtcNow, null);
                _ = ctx.Add(settlement);
            }

            return await ctx.SaveChangesAsync();
        });

    /// <summary>Generates the communication of the first quarter of 2025.</summary>
    /// <param name="client">The client.</param>
    /// <returns>The communication.</returns>
    public static Task<JsonElement> GenerateLipeAsync(this HttpClient client) => client.CreateAsync(LipeRoot, new { year = 2025, quarter = 1 });

    /// <summary>Signs the file of a communication with a fresh self-signed certificate.</summary>
    /// <param name="client">The client.</param>
    /// <param name="id">The communication.</param>
    /// <returns>The signature body.</returns>
    public static async Task<object> SignatureBodyAsync(this HttpClient client, string id)
    {
        var xml = await client.GetStringAsync(new Uri($"{LipeRoot}/{id}/xml", UriKind.Relative));
        using var rsa = RSA.Create(2048);
        var request = new CertificateRequest("CN=Signer", rsa, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
        using var certificate = request.CreateSelfSigned(DateTimeOffset.UtcNow.AddYears(-1), DateTimeOffset.UtcNow.AddYears(10));
        var signature = Convert.ToBase64String(rsa.SignData(Encoding.UTF8.GetBytes(xml), HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1));
        return new { signature, certificate = certificate.ExportCertificatePem() };
    }

    private static Guid Parse(string id) => Guid.Parse(id, CultureInfo.InvariantCulture);
}
