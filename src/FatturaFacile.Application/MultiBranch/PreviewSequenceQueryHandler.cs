// <copyright file="PreviewSequenceQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.MultiBranch;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.MultiBranch;

/// <summary>Handles <see cref="PreviewSequenceQuery"/>.</summary>
/// <param name="branches">The branches.</param>
/// <param name="activities">The separate activities.</param>
/// <param name="scope">The company and branch scope.</param>
/// <param name="timeProvider">The clock.</param>
public sealed class PreviewSequenceQueryHandler(
    IRepository<Branch> branches,
    IRepository<SeparateVatActivityArt36> activities,
    ICompanyBranchProvider scope,
    TimeProvider timeProvider)
    : IRequestHandler<PreviewSequenceQuery, SequencePreviewDto>
{
    /// <inheritdoc/>
    public Task<SequencePreviewDto> Handle(PreviewSequenceQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SequencePreviewDto> HandleCoreAsync(PreviewSequenceQuery request, CancellationToken cancellationToken)
    {
        var branch = await branches.GetByIdAsync(request.BranchId!.Value, cancellationToken).ConfigureAwait(false)
            ?? throw RequestValidationException.ForField("branch_id", "The selected branch id is invalid.");
        if (!scope.Branches.CanAccess(branch.Id))
        {
            throw MultiBranchErrors.BranchNotFound();
        }

        var activity = request.SeparateVatActivityArt36Id is { } activityId
            ? await activities.GetByIdAsync(activityId, cancellationToken).ConfigureAwait(false)
                ?? throw RequestValidationException.ForField("separate_vat_activity_art36_id", "The selected separate vat activity art36 id is invalid.")
            : null;
        var year = request.FiscalYear ?? timeProvider.GetUtcNow().Year;
        var next = (request.CurrentLastNumber ?? 0) + 1L;
        List<string> examples =
        [
            .. new[] { next, next + 1, next + 2 }
                .Select(number => SequencePattern.Render(request.PrefixPattern!, year, branch.BranchCode, activity?.ActivityCode, number, request.PaddingLength ?? 4)),
        ];
        return new SequencePreviewDto(next, examples[0], examples);
    }
}
