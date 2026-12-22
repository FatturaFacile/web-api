// <copyright file="EsterometroClassificationRuleSeeder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Esterometro;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.Infrastructure.Persistence.Seeding;

/// <summary>
/// The global classification rules of the self-invoices (Laravel "EsterometroClassificationRuleSeeder"): one rule for each
/// document type, matched by region, nature and VAT nature of the supplier invoice.
/// </summary>
/// <param name="context">The database context.</param>
public sealed class EsterometroClassificationRuleSeeder(ApplicationDbContext context) : IDataSeeder
{
    /// <inheritdoc/>
    public int Order => 87;

    /// <inheritdoc/>
    public async Task SeedAsync(CancellationToken cancellationToken)
    {
        var existing = await context.Set<SelfInvoiceClassificationRule>()
            .IgnoreQueryFilters()
            .Where(r => r.TenantId == null && r.DeletedAt == null)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        foreach (var definition in Definitions())
        {
            var rule = existing.Find(r => string.Equals(r.Code, definition.Code, StringComparison.Ordinal));
            if (rule is null)
            {
                rule = new SelfInvoiceClassificationRule { Code = definition.Code };
                _ = context.Set<SelfInvoiceClassificationRule>().Add(rule);
            }

            rule.Name = definition.Name;
            rule.DocumentType = definition.DocumentType;
            rule.SupplierRegion = definition.Region;
            rule.SupplierCountryCode = definition.Country;
            rule.TransactionNature = definition.Nature;
            rule.SourceVatNaturePrefix = definition.VatNaturePrefix;
            rule.DefaultVatRate = 22m;
            rule.DefaultDeductibilityPercent = 100m;
            rule.SoggettoEmittente = SelfInvoiceDocumentTypes.BuyerIssuer;
            rule.Priority = definition.Priority;
            rule.LegalReference = definition.LegalReference;
            rule.IsActive = true;
        }

        _ = await context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    private static RuleDefinition[] Definitions() =>
    [
        new("TD16_DOMESTIC_RC_N6", "Reverse charge interno (N6.1–N6.9)", SelfInvoiceDocumentTypes.Td16, EsterometroRegions.Italy, "IT", TransactionNatures.DomesticRc, "N6", Priority: 10, "Art. 17 c.5-6 DPR 633/72"),
        new("TD17_EU_SERVICES", "Servizi da fornitore UE (art. 7-ter)", SelfInvoiceDocumentTypes.Td17, EsterometroRegions.EuropeanUnion, Country: null, TransactionNatures.Services, VatNaturePrefix: null, Priority: 20, "Art. 17 c.2 / Art. 7-ter DPR 633/72"),
        new("TD17_EXTRA_EU_SERVICES", "Servizi da fornitore Extra-UE (autofattura)", SelfInvoiceDocumentTypes.Td17, EsterometroRegions.ExtraEu, Country: null, TransactionNatures.Services, VatNaturePrefix: null, Priority: 30, "Art. 17 c.2 DPR 633/72"),
        new("TD18_EU_GOODS", "Acquisto intracomunitario di beni", SelfInvoiceDocumentTypes.Td18, EsterometroRegions.EuropeanUnion, Country: null, TransactionNatures.Goods, VatNaturePrefix: null, Priority: 40, "Art. 38 DL 331/93"),
        new("TD19_GOODS_IN_ITALY", "Beni già presenti in Italia da fornitore estero", SelfInvoiceDocumentTypes.Td19, EsterometroRegions.Any, Country: null, TransactionNatures.GoodsInItaly, VatNaturePrefix: null, Priority: 50, "Art. 17 c.2 DPR 633/72"),
        new("TD20_REGULARIZATION", "Autofattura regolarizzazione (omessa/irregolare)", SelfInvoiceDocumentTypes.Td20, EsterometroRegions.Any, Country: null, TransactionNatures.Regularization, VatNaturePrefix: null, Priority: 60, "Art. 6 c.8 e 9-bis D.Lgs. 471/97"),
        new("TD28_SAN_MARINO", "Acquisti da San Marino", SelfInvoiceDocumentTypes.Td28, EsterometroRegions.SanMarino, "SM", TransactionNatures.SanMarino, VatNaturePrefix: null, Priority: 70, "DM 21/06/2021"),
    ];

    private sealed record RuleDefinition(string Code, string Name, string DocumentType, string Region, string? Country, string Nature, string? VatNaturePrefix, int Priority, string LegalReference);
}
