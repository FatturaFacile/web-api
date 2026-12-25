// <copyright file="CompensationEngine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.WithholdingRecipients.Calculation;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.WithholdingRecipients;

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>Builds the calculation input from the profile, the declarations on file and what was posted in the tax year.</summary>
/// <param name="records">The recipients.</param>
/// <param name="certificates">The declarations.</param>
public sealed class CompensationEngine(RecipientRecords records, IRepository<AgentReducedWithholdingCertificate> certificates)
{
    /// <summary>Builds the input of a compensation; the gross amount, the payment date and the regime are validated.</summary>
    /// <param name="facts">The facts.</param>
    /// <param name="profile">The recipient; empty for an ad-hoc simulation.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The input.</returns>
    public Task<CompensationInput> InputAsync(CompensationFacts facts, RecipientProfile? profile, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(facts);
        return profile is null ? Task.FromResult(AdHoc(facts)) : FromProfileAsync(facts, profile, cancellationToken);
    }

    private static CompensationInput Base(CompensationFacts facts, string regime)
    {
        var paymentDate = facts.PaymentDate!.Value;
        return new CompensationInput
        {
            Regime = regime,
            Gross = CompensationMath.Round(facts.GrossAmount!.Value),
            PaymentDate = paymentDate,
            TaxYear = CashPeriods.TaxYear(paymentDate, facts.ServiceDate ?? paymentDate),
            PerformanceDays = Math.Max(1, facts.PerformanceDays ?? 1),
            AcquisitionExpenses = facts.AcquisitionExpenses,
        };
    }

    private static CompensationInput AdHoc(CompensationFacts facts) => Base(facts, facts.Regime!) with
    {
        BirthDate = facts.BirthDate,
        TaxCode = facts.TaxCode,
        PriorCompanyIncome = facts.PriorCompanyIncome ?? 0m,
        ThirdPartyIncome = facts.ThirdPartyIncome ?? 0m,
        PriorAvsBase = facts.PriorAvsBase ?? 0m,
        HasReducedWithholdingCertificate = facts.HasReducedCertificate ?? false,
        EnasarcoMandate = facts.EnasarcoMandate,
        FirrEnabled = facts.FirrEnabled ?? false,
        CulturalSector = facts.IsCulturalSector ?? false,
        ActivityType = facts.ActivityType,
    };

    private async Task<CompensationInput> FromProfileAsync(CompensationFacts facts, RecipientProfile profile, CancellationToken cancellationToken)
    {
        var input = Base(facts, profile.Regime);
        var posted = await records.PostedAsync(profile.Id, input.TaxYear, cancellationToken).ConfigureAwait(false);
        var id = profile.Id;
        var on = input.PaymentDate;
        var certified = await certificates.AnyAsync(c => c.RecipientProfileId == id && c.ValidFrom <= on && c.ValidTo >= on, cancellationToken).ConfigureAwait(false);
        return input with
        {
            BirthDate = profile.BirthDate ?? facts.BirthDate,
            TaxCode = profile.TaxCode ?? facts.TaxCode,
            PriorCompanyIncome = posted.Sum(s => s.GrossAmount),
            ThirdPartyIncome = profile.ThirdPartyIncomeYear == input.TaxYear ? profile.ThirdPartyYtdIncome : 0m,
            PriorAvsBase = posted.Sum(s => s.AvsBase),
            HasReducedWithholdingCertificate = certified,
            EnasarcoMandate = profile.EnasarcoMandate ?? facts.EnasarcoMandate,
            FirrEnabled = profile.FirrEnabled,
            CulturalSector = profile.IsCulturalSector,
            ActivityType = profile.ActivityType ?? facts.ActivityType,
        };
    }
}
