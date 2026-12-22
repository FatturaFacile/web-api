// <copyright file="SelfInvoiceClassifier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Esterometro;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Esterometro;

/// <summary>
/// The deterministic classification of the supplier invoices that need a self-invoice or an integration (Laravel
/// "SelfInvoiceClassifierService"): the type is found from the region of the supplier and the nature of the transaction, then the
/// rules of the company and the global ones give the VAT.
/// </summary>
/// <param name="rules">The classification rules.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="passiveLines">The lines of the supplier invoices.</param>
/// <param name="translator">The translator of the warnings.</param>
public sealed class SelfInvoiceClassifier(
    IRepository<SelfInvoiceClassificationRule> rules,
    IRepository<Contact> contacts,
    IRepository<PassiveInvoiceLine> passiveLines,
    ITranslator translator)
{
    private const string Info = "info";
    private const string Warning = "warning";
    private const string VatNatureReverseChargePrefix = "N6";
    private const decimal FallbackVatRate = 22m;
    private const decimal FallbackDeductibility = 100m;

    /// <summary>Classifies a supplier invoice, optionally with a type or a nature chosen by the user.</summary>
    /// <param name="invoice">The supplier invoice.</param>
    /// <param name="overrideType">The type chosen by the user.</param>
    /// <param name="overrideNature">The nature chosen by the user.</param>
    /// <param name="regularizationTrigger">What triggers a regularization.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The classification.</returns>
    public Task<ClassificationResultDto> ClassifyPassiveInvoiceAsync(PassiveInvoice invoice, string? overrideType, string? overrideNature, string? regularizationTrigger, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        return ClassifyPassiveInvoiceCoreAsync(invoice, overrideType, overrideNature, regularizationTrigger, cancellationToken);
    }

    /// <summary>Classifies from explicit fiscal attributes.</summary>
    /// <param name="input">The attributes.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The classification.</returns>
    public Task<ClassificationResultDto> ClassifyAsync(ClassificationInput input, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(input);
        return ClassifyCoreAsync(input, cancellationToken);
    }

    private static Dictionary<string, object?> Pair(params (string Name, string Value)[] values) =>
        values.ToDictionary(v => v.Name, v => (object?)v.Value, StringComparer.Ordinal);

    private static string? DetermineSuggestedType(string region, string country, string nature, string? sourceVatNature, bool hasCustomsImportBill, string? regularizationTrigger)
    {
        if (regularizationTrigger is not null || string.Equals(nature, TransactionNatures.Regularization, StringComparison.Ordinal))
        {
            return SelfInvoiceDocumentTypes.Td20;
        }

        if (string.Equals(country, "SM", StringComparison.Ordinal) || string.Equals(nature, TransactionNatures.SanMarino, StringComparison.Ordinal))
        {
            return SelfInvoiceDocumentTypes.Td28;
        }

        if (string.Equals(region, EsterometroRegions.Italy, StringComparison.Ordinal))
        {
            var reverseCharge = string.Equals(nature, TransactionNatures.DomesticRc, StringComparison.Ordinal)
                || sourceVatNature?.StartsWith(VatNatureReverseChargePrefix, StringComparison.Ordinal) == true;
            return reverseCharge ? SelfInvoiceDocumentTypes.Td16 : null;
        }

        var goods = string.Equals(nature, TransactionNatures.Goods, StringComparison.Ordinal);
        if (hasCustomsImportBill && goods)
        {
            return null;
        }

        var type = SelfInvoiceDocumentTypes.Td17;
        if (goods)
        {
            type = string.Equals(region, EsterometroRegions.EuropeanUnion, StringComparison.Ordinal) ? SelfInvoiceDocumentTypes.Td18 : SelfInvoiceDocumentTypes.Td19;
        }

        if (string.Equals(nature, TransactionNatures.GoodsInItaly, StringComparison.Ordinal))
        {
            type = SelfInvoiceDocumentTypes.Td19;
        }

        return type;
    }

    private static string InferTransactionNature(string countryCode, bool hasReverseCharge, string? regularizationTrigger)
    {
        var inferred = countryCode switch
        {
            "SM" => TransactionNatures.SanMarino,
            "IT" => hasReverseCharge ? TransactionNatures.DomesticRc : TransactionNatures.Services,
            _ => TransactionNatures.Services,
        };
        return regularizationTrigger is null ? inferred : TransactionNatures.Regularization;
    }

    private static bool Matches(SelfInvoiceClassificationRule rule, string country, string region, string nature, string? sourceVatNature)
    {
        var countryOk = rule.SupplierCountryCode is null || string.Equals(rule.SupplierCountryCode, country, StringComparison.OrdinalIgnoreCase);
        var regionOk = string.Equals(rule.SupplierRegion, EsterometroRegions.Any, StringComparison.OrdinalIgnoreCase) || string.Equals(rule.SupplierRegion, region, StringComparison.OrdinalIgnoreCase);
        var natureOk = string.Equals(rule.TransactionNature, "ANY", StringComparison.OrdinalIgnoreCase) || string.Equals(rule.TransactionNature, nature, StringComparison.OrdinalIgnoreCase);
        var prefixOk = rule.SourceVatNaturePrefix is null || sourceVatNature?.StartsWith(rule.SourceVatNaturePrefix.ToUpperInvariant(), StringComparison.Ordinal) == true;
        return countryOk && regionOk && natureOk && prefixOk;
    }

    private async Task<ClassificationResultDto> ClassifyPassiveInvoiceCoreAsync(PassiveInvoice invoice, string? overrideType, string? overrideNature, string? regularizationTrigger, CancellationToken cancellationToken)
    {
        var supplier = await contacts.GetByIdAsync(invoice.SupplierId, cancellationToken).ConfigureAwait(false);
        var country = string.IsNullOrWhiteSpace(supplier?.Country) ? "IT" : supplier.Country.Trim().ToUpperInvariant();
        var lines = await passiveLines.ListAsync(l => l.PassiveInvoiceId == invoice.Id, cancellationToken).ConfigureAwait(false);
        var natures = lines
            .OrderBy(l => l.LineNumber)
            .Select(l => l.VatNature?.Trim().ToUpperInvariant())
            .OfType<string>()
            .Where(n => n.Length > 0)
            .ToList();
        var reverseCharge = natures.Find(n => n.StartsWith(VatNatureReverseChargePrefix, StringComparison.Ordinal));
        var sourceVatNature = reverseCharge ?? natures.FirstOrDefault();
        var nature = overrideNature ?? InferTransactionNature(country, reverseCharge is not null, regularizationTrigger);
        return await ClassifyCoreAsync(
            new ClassificationInput(country, nature)
            {
                SourceVatNature = sourceVatNature,
                SupplierChargedItalianVat = invoice.TotalTax > 0m && string.Equals(country, "SM", StringComparison.Ordinal),
                RegularizationTrigger = regularizationTrigger,
                OverrideType = overrideType,
            },
            cancellationToken).ConfigureAwait(false);
    }

    private async Task<ClassificationResultDto> ClassifyCoreAsync(ClassificationInput input, CancellationToken cancellationToken)
    {
        var country = string.IsNullOrWhiteSpace(input.SupplierCountryCode) ? "IT" : input.SupplierCountryCode.Trim().ToUpperInvariant();
        var region = EsterometroRegions.Resolve(country);
        var vatNature = input.SourceVatNature?.Trim().ToUpperInvariant();
        List<ComplianceWarningDto> warnings = [];
        if (input.HasCustomsImportBill && !string.Equals(region, EsterometroRegions.Italy, StringComparison.Ordinal))
        {
            warnings.Add(await WarnAsync("CUSTOMS_IMPORT_BILL_PRESENT", Info, "esterometro.warnings.customs_import_bill", "A customs import bill covers the goods: no self-invoice is needed.", Pair(), cancellationToken).ConfigureAwait(false));
        }

        var suggested = DetermineSuggestedType(region, country, input.TransactionNature, vatNature, input.HasCustomsImportBill, input.RegularizationTrigger);
        var rule = suggested is null ? null : await FindRuleAsync(suggested, region, country, input.TransactionNature, vatNature, cancellationToken).ConfigureAwait(false);
        var finalType = input.OverrideType ?? suggested;
        var overridden = input.OverrideType is not null && suggested is not null && !string.Equals(input.OverrideType, suggested, StringComparison.Ordinal);
        if (overridden)
        {
            warnings.Add(await WarnAsync("MANUAL_TYPE_OVERRIDE", Warning, "esterometro.warnings.manual_type_override", $"The type {input.OverrideType} replaces the suggested type {suggested}.", Pair(("suggested", suggested!), ("selected", input.OverrideType!)), cancellationToken).ConfigureAwait(false));
        }

        if (string.Equals(finalType, SelfInvoiceDocumentTypes.Td28, StringComparison.Ordinal) && input.SupplierChargedItalianVat)
        {
            warnings.Add(await WarnAsync("SAN_MARINO_VAT_CHARGED", Info, "esterometro.warnings.san_marino_vat_charged", "The San Marino supplier charged Italian VAT: check that the VAT is not paid twice.", Pair(), cancellationToken).ConfigureAwait(false));
        }

        if (finalType is not null && SelfInvoiceDocumentTypes.RequiresForeignSupplier(finalType) && string.Equals(region, EsterometroRegions.Italy, StringComparison.Ordinal))
        {
            warnings.Add(await WarnAsync("FOREIGN_TYPE_WITH_IT_SUPPLIER", Warning, "esterometro.warnings.foreign_type_with_it_supplier", $"The type {finalType} is meant for a foreign supplier.", Pair(("type", finalType)), cancellationToken).ConfigureAwait(false));
        }

        if (string.Equals(finalType, SelfInvoiceDocumentTypes.Td16, StringComparison.Ordinal) && !string.Equals(region, EsterometroRegions.Italy, StringComparison.Ordinal))
        {
            warnings.Add(await WarnAsync("TD16_WITH_FOREIGN_SUPPLIER", Warning, "esterometro.warnings.td16_with_foreign_supplier", "The type TD16 is meant for a supplier established in Italy.", Pair(), cancellationToken).ConfigureAwait(false));
        }

        return new ClassificationResultDto(
            finalType is not null,
            suggested,
            finalType,
            overridden,
            country,
            region,
            input.TransactionNature,
            vatNature,
            rule?.DefaultVatRate ?? FallbackVatRate,
            rule?.DefaultVatNature,
            rule?.DefaultDeductibilityPercent ?? FallbackDeductibility,
            rule?.SoggettoEmittente ?? SelfInvoiceDocumentTypes.BuyerIssuer,
            rule?.Code,
            rule?.LegalReference ?? (finalType is null ? null : SelfInvoiceDocumentTypes.LegalReference(finalType)),
            warnings);
    }

    private async Task<ComplianceWarningDto> WarnAsync(string code, string severity, string key, string fallback, Dictionary<string, object?> parameters, CancellationToken cancellationToken)
    {
        var message = await translator.TranslateAsync(key, locale: null, parameters.Count == 0 ? null : parameters, cancellationToken).ConfigureAwait(false);
        return new ComplianceWarningDto(code, severity, message ?? fallback);
    }

    private async Task<SelfInvoiceClassificationRule?> FindRuleAsync(string documentType, string region, string country, string nature, string? sourceVatNature, CancellationToken cancellationToken)
    {
        var candidates = await rules.ListAsync(r => r.IsActive && r.DocumentType == documentType, cancellationToken).ConfigureAwait(false);
        return candidates
            .OrderBy(r => r.TenantId is null ? 1 : 0)
            .ThenBy(r => r.Priority)
            .FirstOrDefault(r => Matches(r, country, region, nature, sourceVatNature));
    }
}
