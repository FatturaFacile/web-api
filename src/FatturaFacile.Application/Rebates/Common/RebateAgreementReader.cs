// <copyright file="RebateAgreementReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Rebates;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Rebates.Common;

/// <summary>
/// Presents rebate agreements with their tiers, the name of their customer or supplier and, when asked, their contributions.
/// </summary>
/// <param name="tiers">The tiers.</param>
/// <param name="contributions">The contributions.</param>
/// <param name="contacts">The customers and suppliers.</param>
/// <param name="accruals">The accruals, which give the open rebate.</param>
public sealed class RebateAgreementReader(IRepository<RebateTier> tiers, IRepository<RebateContribution> contributions, IRepository<Contact> contacts, IRepository<RebateAccrual> accruals)
{
    /// <summary>Presents a contribution.</summary>
    /// <param name="contribution">The contribution.</param>
    /// <returns>The contribution as the API shows it.</returns>
    public static RebateContributionDto Present(RebateContribution contribution)
    {
        ArgumentNullException.ThrowIfNull(contribution);
        return new RebateContributionDto(contribution.Id, contribution.AgreementId, contribution.Kind, contribution.Description, contribution.Amount, contribution.DueOn, contribution.Status, contribution.AccrualId);
    }

    /// <summary>Presents agreements, loading their tiers, contacts and (optionally) contributions in a few queries.</summary>
    /// <param name="agreements">The agreements.</param>
    /// <param name="withContributions">Whether the contributions are listed.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The agreements as the API shows them, in the same order.</returns>
    public Task<IReadOnlyList<RebateAgreementDto>> PresentAsync(IReadOnlyList<RebateAgreement> agreements, bool withContributions, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(agreements);
        return PresentCoreAsync(agreements, withContributions, cancellationToken);
    }

    /// <summary>Loads the tiers of an agreement from the lowest threshold.</summary>
    /// <param name="agreementId">The agreement.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tiers.</returns>
    public async Task<IReadOnlyList<RebateTier>> TiersOfAsync(Guid agreementId, CancellationToken cancellationToken)
    {
        var found = await tiers.ListAsync(t => t.AgreementId == agreementId, cancellationToken).ConfigureAwait(false);
        return [.. found.OrderBy(t => t.ThresholdAmount)];
    }

    private async Task<IReadOnlyList<RebateAgreementDto>> PresentCoreAsync(IReadOnlyList<RebateAgreement> agreements, bool withContributions, CancellationToken cancellationToken)
    {
        if (agreements.Count == 0)
        {
            return [];
        }

        var ids = agreements.Select(a => a.Id).ToList();
        var contactIds = agreements.Select(a => a.ContactId).Distinct().ToList();
        var scale = (await tiers.ListAsync(t => ids.Contains(t.AgreementId), cancellationToken).ConfigureAwait(false))
            .OrderBy(t => t.ThresholdAmount)
            .ToLookup(t => t.AgreementId);
        var names = (await contacts.ListAsync(c => contactIds.Contains(c.Id), cancellationToken).ConfigureAwait(false))
            .ToDictionary(c => c.Id, c => c.DisplayName);
        ILookup<Guid, RebateContribution>? planned = null;
        if (withContributions)
        {
            planned = (await contributions.ListAsync(c => ids.Contains(c.AgreementId), cancellationToken).ConfigureAwait(false))
                .OrderBy(c => c.DueOn)
                .ThenBy(c => c.Id)
                .ToLookup(c => c.AgreementId);
        }

        var open = (await accruals.ListAsync(x => ids.Contains(x.AgreementId) && x.Status == RebateAccrualStatuses.Accrued, cancellationToken).ConfigureAwait(false))
            .GroupBy(x => x.AgreementId)
            .ToDictionary(g => g.Key, g => Math.Round(g.Sum(x => x.RebateAmount), 2, MidpointRounding.AwayFromZero));
        var presented = new List<RebateAgreementDto>(agreements.Count);
        foreach (var a in agreements)
        {
            IReadOnlyList<RebateContributionDto>? listed = planned is null ? null : [.. planned[a.Id].Select(Present)];
            IReadOnlyList<RebateTierDto> steps = [.. scale[a.Id].Select(t => new RebateTierDto(t.Id, t.ThresholdAmount, t.RatePercent, t.FlatAmount))];
            presented.Add(new RebateAgreementDto(
                a.Id,
                a.Code,
                a.Name,
                a.Direction,
                a.ContactId,
                names.GetValueOrDefault(a.ContactId),
                a.TierMode,
                a.StartsOn,
                a.EndsOn,
                a.Currency,
                a.Status,
                a.Notes,
                a.RebateType,
                a.SupplierContractId,
                a.FixedBonusTarget,
                a.FixedBonusAmount,
                a.AccrualFrequency,
                a.AccrualAccountId,
                a.IncomeAccountId,
                a.Version,
                listed,
                steps,
                open.GetValueOrDefault(a.Id),
                a.CreatedAt,
                a.UpdatedAt));
        }

        return presented;
    }
}
