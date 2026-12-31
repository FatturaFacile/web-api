// <copyright file="PreviewDonorCertificatesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.DonorCertificates;

/// <summary>Handles <see cref="PreviewDonorCertificatesQuery"/>.</summary>
/// <param name="gate">The capability gate.</param>
/// <param name="donations">The donations.</param>
/// <param name="donors">The donors.</param>
/// <param name="jurisdiction">The jurisdiction.</param>
/// <param name="protector">The protector of the donor data.</param>
/// <param name="timeProvider">The clock.</param>
public sealed class PreviewDonorCertificatesQueryHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationDonation> donations,
    IRepository<AssociationDonor> donors,
    AssociationJurisdiction jurisdiction,
    ISecretProtector protector,
    TimeProvider timeProvider)
    : IRequestHandler<PreviewDonorCertificatesQuery, IReadOnlyList<DonorCertificatePreviewDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<DonorCertificatePreviewDto>> Handle(PreviewDonorCertificatesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<DonorCertificatePreviewDto>> HandleCoreAsync(PreviewDonorCertificatesQuery request, CancellationToken cancellationToken)
    {
        await gate.RequireFinanceAsync(cancellationToken).ConfigureAwait(false);
        var year = request.Year ?? timeProvider.GetUtcNow().Year;
        var pending = await PendingDonations.ListAsync(donations, year, request.DonorId, cancellationToken).ConfigureAwait(false);
        var ids = pending.Select(d => d.DonorId!.Value).Distinct().ToList();
        var people = (await donors.ListAsync(d => ids.Contains(d.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(d => d.Id);
        var italian = string.Equals(await jurisdiction.CurrentAsync(cancellationToken).ConfigureAwait(false), AssociationJurisdiction.Italy, StringComparison.Ordinal);
        var rows = new List<DonorCertificatePreviewDto>();
        foreach (var group in pending.GroupBy(d => d.DonorId!.Value))
        {
            if (!people.TryGetValue(group.Key, out var donor))
            {
                continue;
            }

            var taxCode = donor.TaxCodeProtected is null ? null : protector.Unprotect(donor.TaxCodeProtected);
            var deductible = group.Where(d => d.IsTaxDeductible).Sum(d => d.Amount);
            rows.Add(new DonorCertificatePreviewDto(
                group.Key,
                protector.Unprotect(donor.NameProtected),
                taxCode,
                group.Count(),
                deductible,
                group.Where(d => !d.IsTaxDeductible).Sum(d => d.Amount),
                deductible > 0,
                italian && string.IsNullOrEmpty(taxCode),
                [.. group.Where(d => !d.IsTaxDeductible && d.NonDeductibleReason != null).Select(d => d.NonDeductibleReason!).Distinct(StringComparer.Ordinal)]));
        }

        return [.. rows.OrderBy(r => r.DonorName, StringComparer.Ordinal)];
    }
}
