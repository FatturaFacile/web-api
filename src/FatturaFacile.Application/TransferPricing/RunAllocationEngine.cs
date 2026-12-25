// <copyright file="RunAllocationEngine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.TransferPricing;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>
/// The cost plus allocation: classifies every cost, spreads it over the agreements by the certified driver with a penny
/// reconciliation and applies the mark-up of each agreement to its share of the eligible base. No database access.
/// </summary>
public static class RunAllocationEngine
{
    private const decimal KeyTolerance = 0.005m;

    /// <summary>Allocates the costs.</summary>
    /// <param name="costs">The costs.</param>
    /// <param name="agreements">The agreements.</param>
    /// <param name="exchangeRate">The rate to the run currency.</param>
    /// <param name="overrides">The manual reclassifications by source.</param>
    /// <returns>The allocation.</returns>
    public static RunAllocation Allocate(
        IEnumerable<RunCost> costs,
        IReadOnlyList<TransferPricingAgreement> agreements,
        decimal exchangeRate,
        IReadOnlyDictionary<string, RunOverride> overrides)
    {
        ArgumentNullException.ThrowIfNull(costs);
        ArgumentNullException.ThrowIfNull(agreements);
        ArgumentNullException.ThrowIfNull(overrides);
        var weights = DriverWeights(agreements);
        var lines = new List<TransferPricingRunLine>();
        var total = 0m;
        foreach (var cost in costs)
        {
            var applicable = agreements.Where(a => a.SharedCostCenterIds is not { Count: > 0 } centers || (cost.CostCenterId is { } id && centers.Contains(id))).ToList();
            if (applicable.Count == 0)
            {
                continue;
            }

            var raw = Math.Round(cost.Amount * exchangeRate, 2, MidpointRounding.AwayFromZero);
            total += raw;
            lines.AddRange(Lines(cost, raw, applicable, weights, overrides.GetValueOrDefault(cost.SourceId)));
        }

        return new RunAllocation(lines, total, weights);
    }

    /// <summary>Gets the weight of every agreement under its certified driver.</summary>
    /// <param name="agreements">The agreements.</param>
    /// <returns>The driver value by agreement.</returns>
    /// <exception cref="BusinessRuleViolationException">The drivers are missing, uncertified, mixed or incomplete.</exception>
    public static IReadOnlyDictionary<Guid, decimal> DriverWeights(IReadOnlyList<TransferPricingAgreement> agreements)
    {
        ArgumentNullException.ThrowIfNull(agreements);
        if (agreements.Count == 0)
        {
            throw TransferPricingErrors.AgreementsRequired();
        }

        var driver = agreements[0].AllocationDriver;
        var weights = new Dictionary<Guid, decimal>();
        foreach (var agreement in agreements)
        {
            weights[agreement.Id] = Weight(agreement, driver);
        }

        var sum = weights.Values.Sum();
        return string.Equals(driver, "CUSTOM_KEY", StringComparison.Ordinal) && Math.Abs(sum - 100m) > KeyTolerance
            ? throw TransferPricingErrors.CustomKeyNot100(sum)
            : weights;
    }

    private static decimal Weight(TransferPricingAgreement agreement, string driver)
    {
        if (!string.Equals(agreement.AllocationDriver, driver, StringComparison.Ordinal))
        {
            throw TransferPricingErrors.MixedDrivers();
        }

        var certified = agreement.DriverCertifiedValues;
        if (certified?.Value is not { } value || value <= 0m)
        {
            throw TransferPricingErrors.DriverValueMissing(agreement.ContractCode);
        }

#pragma warning disable IDE0046 // A nested conditional would hide the two different refusals.
        if (string.IsNullOrWhiteSpace(certified.CertifiedAt))
        {
            throw TransferPricingErrors.DriverNotCertified(agreement.ContractCode);
        }
#pragma warning restore IDE0046

        return value;
    }

    private static IEnumerable<TransferPricingRunLine> Lines(
        RunCost cost,
        decimal raw,
        List<TransferPricingAgreement> applicable,
        IReadOnlyDictionary<Guid, decimal> weights,
        RunOverride? manual)
    {
        var original = CostClassifier.Classify(cost, applicable.SelectMany(a => a.ClassificationRules ?? []));
        var classification = manual?.Classification ?? original;
        decimal[] own = [.. applicable.Select(a => weights[a.Id])];
        var parts = LargestRemainder.Split(raw, own);
        var sum = own.Sum();
        return applicable.Select((agreement, index) =>
        {
            var line = Line(cost, agreement, classification, parts[index]);
            line.RawAmount = raw;
            line.DriverSharePct = Math.Round(own[index] / sum * 100m, 6, MidpointRounding.AwayFromZero);
            line.OriginalClassification = manual is null ? null : original;
            line.OverrideNote = manual?.Note;
            return line;
        });
    }

    private static TransferPricingRunLine Line(RunCost cost, TransferPricingAgreement agreement, string classification, decimal allocated)
    {
        var charged = !string.Equals(classification, TransferPricingRunVocabulary.ShareholderExcluded, StringComparison.Ordinal);
        var percentage = charged && !string.Equals(classification, TransferPricingRunVocabulary.PassThrough, StringComparison.Ordinal) ? agreement.MarkupPercentage : 0m;
        var markup = Math.Round(allocated * percentage / 100m, 2, MidpointRounding.AwayFromZero);
        var driver = agreement.DriverCertifiedValues;
        return new TransferPricingRunLine
        {
            AgreementId = agreement.Id,
            RecipientTenantId = agreement.RecipientTenantId,
            RecipientCompanyId = agreement.RecipientCompanyId,
            CostClassification = classification,
            AllocatedBaseAmount = allocated,
            MarkupPct = percentage,
            MarkupAmount = markup,
            TotalLineAmount = charged ? allocated + markup : 0m,
            SourceReferenceType = TransferPricingRunVocabulary.LedgerSource,
            SourceReferenceId = cost.SourceId,
            SourceDescription = cost.Description,
            AccountCode = cost.AccountCode,
            CostCenterId = cost.CostCenterId,
            PostingDate = cost.PostingDate,
            BenefitTestEvidenceJson = JsonSerializer.Serialize(
                new RunLineEvidence(cost.NatureType, cost.SourceType, agreement.AllocationDriver, driver?.Value, driver?.CertifiedBy, driver?.CertifiedAt)),
        };
    }
}
