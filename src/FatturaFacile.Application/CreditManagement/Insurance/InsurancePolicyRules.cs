// <copyright file="InsurancePolicyRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.CreditManagement.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.CreditManagement;
using FatturaFacile.Domain.Receivables;
using FluentValidation.Results;

namespace FatturaFacile.Application.CreditManagement.Insurance;

/// <summary>The rules of a credit insurance policy (Laravel "InsurancePolicyRequest" and "InsuranceService").</summary>
public static class InsurancePolicyRules
{
    /// <summary>The highest total cover that can be recorded.</summary>
    public const decimal MaxAmount = 999_999_999_999m;

    private const int CurrencyLength = 3;

    /// <summary>Checks the fields.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="body">The fields.</param>
    /// <param name="presence">The presence of the mandatory fields.</param>
    public static void Check(ICollection<ValidationFailure> failures, IInsurancePolicyBody body, Presence presence)
    {
        ArgumentNullException.ThrowIfNull(body);
        ContractRules.Text(failures, "insurer", body.Insurer, presence, 160);
        ContractRules.Text(failures, "policy_number", body.PolicyNumber, presence, 80);
        _ = ContractRules.Filled(failures, "starts_on", body.StartsOn, presence);
        _ = ContractRules.Filled(failures, "ends_on", body.EndsOn, presence);
        ContractRules.Text(failures, "currency", body.Currency, presence, CurrencyLength);
        if (body.Currency.Value is { Length: > 0 and < CurrencyLength })
        {
            ContractRules.Add(failures, "currency", "The currency field must be 3 characters.");
        }

        ContractRules.Amount(failures, "coverage_percentage", body.CoveragePercentage, presence, 0m, 100m, minExclusive: true);
        ContractRules.Amount(failures, "max_total_cover", body.MaxTotalCover, Presence.Optional, 0m, MaxAmount, minExclusive: true);
        ContractRules.OneOf(failures, "status", body.Status, Presence.Optional, CreditInsurancePolicyStatuses.All);
        ContractRules.Text(failures, "notes", body.Notes, Presence.Optional, 2000);
    }

    /// <summary>Copies the sent fields to a policy; a null max total cover or notes clears the field.</summary>
    /// <param name="policy">The policy.</param>
    /// <param name="body">The fields.</param>
    public static void Apply(CreditInsurancePolicy policy, IInsurancePolicyBody body)
    {
        ArgumentNullException.ThrowIfNull(policy);
        ArgumentNullException.ThrowIfNull(body);
        policy.Insurer = body.Insurer.Value ?? policy.Insurer;
        policy.PolicyNumber = body.PolicyNumber.Value ?? policy.PolicyNumber;
        policy.StartsOn = body.StartsOn.Value ?? policy.StartsOn;
        policy.EndsOn = body.EndsOn.Value ?? policy.EndsOn;
        policy.Currency = body.Currency.Value?.ToUpperInvariant() ?? policy.Currency;
        policy.CoveragePercentage = body.CoveragePercentage.Value is { } percentage ? ReceivablesMath.Round(percentage) : policy.CoveragePercentage;
        policy.MaxTotalCover = body.MaxTotalCover.HasValue ? Rounded(body.MaxTotalCover.Value) : policy.MaxTotalCover;
        policy.Status = body.Status.Value ?? policy.Status;
        policy.Notes = body.Notes.HasValue ? body.Notes.Value : policy.Notes;
    }

    /// <summary>Fails when the policy does not end after it starts.</summary>
    /// <param name="policy">The policy.</param>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The policy ends on or before its first day.</exception>
    public static void EnsureDates(CreditInsurancePolicy policy)
    {
        ArgumentNullException.ThrowIfNull(policy);
        if (policy.EndsOn <= policy.StartsOn)
        {
            throw CreditManagementErrors.InsuranceDates();
        }
    }

    private static decimal? Rounded(decimal? value) => value is { } amount ? ReceivablesMath.Round(amount) : null;
}
