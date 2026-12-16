// <copyright file="LeaseMeasurer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.LeaseAccounting.Common;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.LeaseAccounting;

namespace FatturaFacile.Application.LeaseAccounting.Measurement;

/// <summary>The measurement of a lease from its terms and the business rules that tie the terms together.</summary>
public static class LeaseMeasurer
{
    /// <summary>The months the company is reasonably certain to use the asset.</summary>
    /// <param name="contract">The lease.</param>
    /// <returns>The term and the extension that will be exercised.</returns>
    public static int EffectiveTerm(LeaseContract contract)
    {
        ArgumentNullException.ThrowIfNull(contract);
        return contract.TermMonths + (contract.ExtensionReasonablyCertain ? contract.ExtensionMonths ?? 0 : 0);
    }

    /// <summary>Whether the lease elects a recognition exemption.</summary>
    /// <param name="contract">The lease.</param>
    /// <returns><see langword="true"/> when it is expensed.</returns>
    public static bool IsExempt(LeaseContract contract)
    {
        ArgumentNullException.ThrowIfNull(contract);
        return !string.Equals(contract.Exemption, LeaseCatalog.NoExemption, StringComparison.Ordinal);
    }

    /// <summary>
    /// The cash flows of a version: a fixed escalation is part of the measurement, an index-linked one is not; the purchase
    /// option price is paid with the last period when it is reasonably certain.
    /// </summary>
    /// <param name="contract">The lease.</param>
    /// <param name="payment">The payment at the first period.</param>
    /// <returns>The terms.</returns>
    public static LeaseTerms Terms(LeaseContract contract, decimal payment)
    {
        ArgumentNullException.ThrowIfNull(contract);
        var escalation = string.Equals(contract.EscalationType, LeaseCatalog.FixedEscalation, StringComparison.Ordinal) ? contract.EscalationRatePercent : 0m;
        var option = contract.PurchaseOptionReasonablyCertain ? contract.PurchaseOptionPrice : null;
        return new LeaseTerms(payment, LeaseCatalog.FrequencyMonths(contract.PaymentFrequency), contract.PaymentTiming, escalation, option);
    }

    /// <summary>Checks the rules that tie the terms of a lease together.</summary>
    /// <param name="contract">The lease.</param>
    /// <exception cref="FieldRuleViolationException">The terms contradict each other.</exception>
    public static void EnsureConsistent(LeaseContract contract)
    {
        ArgumentNullException.ThrowIfNull(contract);
        if (contract.ExtensionReasonablyCertain && (contract.ExtensionMonths ?? 0) < 1)
        {
            throw LeaseErrors.ExtensionRequired();
        }

        var term = EffectiveTerm(contract);
        if (term > LeaseCatalog.MaxTermMonths)
        {
            throw LeaseErrors.TermTooLong("term_months", LeaseCatalog.MaxTermMonths);
        }

        var frequency = LeaseCatalog.FrequencyMonths(contract.PaymentFrequency);
        if (term % frequency != 0)
        {
            throw LeaseErrors.TermMultiple(term, frequency);
        }

        EnsurePurchaseOption(contract, term);
        EnsureExemption(contract, term);
    }

    /// <summary>The measurement a lease gets on activation.</summary>
    /// <param name="contract">The lease.</param>
    /// <returns>The liability, the asset and the schedule.</returns>
    /// <exception cref="FieldRuleViolationException">The lease is exempt, contradicts itself or has no positive asset.</exception>
    public static LeaseMeasurement Initial(LeaseContract contract)
    {
        ArgumentNullException.ThrowIfNull(contract);
        if (IsExempt(contract))
        {
            throw LeaseErrors.ExemptNotMeasured("exemption");
        }

        EnsureConsistent(contract);
        var end = EffectiveTerm(contract);
        var terms = Terms(contract, contract.PaymentAmount);
        var plan = LeaseCalculator.PaymentPlan(terms, 1, end);
        var liability = LeaseCalculator.PresentValue(plan, contract.IncrementalBorrowingRatePercent);
        var asset = LeaseMoney.Round(liability + contract.InitialDirectCosts - contract.IncentivesReceived);
        if (asset <= 0m)
        {
            throw LeaseErrors.NegativeRightOfUse();
        }

        var months = LeaseCalculator.DepreciationMonths(1, end, contract.UsefulLifeMonths, contract.PurchaseOptionReasonablyCertain);
        var lines = LeaseCalculator.BuildLines(plan, new LeaseOpening(contract.CommencementDate, contract.IncrementalBorrowingRatePercent, liability, asset, months));
        return new LeaseMeasurement(contract.IncrementalBorrowingRatePercent, contract.PaymentAmount, liability, asset, LeaseCalculator.TotalPayments(plan), end, lines);
    }

    private static void EnsurePurchaseOption(LeaseContract contract, int term)
    {
        if (!contract.PurchaseOptionReasonablyCertain)
        {
            return;
        }

        if (contract.PurchaseOptionPrice is null || contract.UsefulLifeMonths is null)
        {
            throw LeaseErrors.PurchaseOptionRequired();
        }

        if (contract.UsefulLifeMonths < term)
        {
            throw LeaseErrors.UsefulLifeShort();
        }
    }

    private static void EnsureExemption(LeaseContract contract, int term)
    {
        if (string.Equals(contract.Exemption, LeaseCatalog.ShortTerm, StringComparison.Ordinal)
            && (term > LeaseCatalog.ShortTermMaxMonths || contract.PurchaseOptionReasonablyCertain))
        {
            throw LeaseErrors.ShortTermLimit(LeaseCatalog.ShortTermMaxMonths);
        }

        if (!string.Equals(contract.Exemption, LeaseCatalog.LowValue, StringComparison.Ordinal))
        {
            return;
        }

        if (contract.UnderlyingAssetValue is not { } value)
        {
            throw LeaseErrors.LowValueRequired();
        }

        if (value > LeaseCatalog.LowValueThreshold)
        {
            throw LeaseErrors.LowValueLimit(LeaseMoney.Text(value), LeaseMoney.Text(LeaseCatalog.LowValueThreshold), contract.Currency);
        }
    }
}
