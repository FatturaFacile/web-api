// <copyright file="ListDisposalCandidatesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>Handles <see cref="ListDisposalCandidatesQuery"/>.</summary>
/// <param name="assessor">The disposal assessor.</param>
public sealed class ListDisposalCandidatesQueryHandler(DisposalAssessor assessor)
    : IRequestHandler<ListDisposalCandidatesQuery, IReadOnlyList<DisposalCandidateDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<DisposalCandidateDto>> Handle(ListDisposalCandidatesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<DisposalCandidateDto>> HandleCoreAsync(ListDisposalCandidatesQuery request, CancellationToken cancellationToken)
    {
        var rows = await assessor.CandidatesAsync(cancellationToken).ConfigureAwait(false);
        return
        [
            .. rows.Where(a => !request.OnlyEligible || a.Eligible).Select(a => new DisposalCandidateDto
            {
                PackageId = a.Package.Id,
                Name = a.Package.Name,
                DocumentClass = a.Package.DocumentClass,
                ItemsCount = a.Package.ItemsCount,
                TotalBytes = a.Package.TotalBytes,
                ClosedAt = a.Package.ClosedAt,
                RetentionUntil = a.Package.RetentionUntil!.Value,
                ExpiryDate = a.ExpiryDate,
                Eligible = a.Eligible,
                BlockedReason = a.BlockedReason,
            }),
        ];
    }
}
