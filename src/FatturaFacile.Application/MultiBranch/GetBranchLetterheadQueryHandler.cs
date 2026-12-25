// <copyright file="GetBranchLetterheadQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.MultiBranch;

/// <summary>Handles <see cref="GetBranchLetterheadQuery"/>.</summary>
/// <param name="records">The branches the user may work on.</param>
/// <param name="jurisdiction">The jurisdiction of the tenant.</param>
public sealed class GetBranchLetterheadQueryHandler(BranchRecords records, MultiBranchJurisdiction jurisdiction)
    : IRequestHandler<GetBranchLetterheadQuery, BranchLetterheadDto>
{
    /// <inheritdoc/>
    public Task<BranchLetterheadDto> Handle(GetBranchLetterheadQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BranchLetterheadDto> HandleCoreAsync(GetBranchLetterheadQuery request, CancellationToken cancellationToken)
    {
        var branch = await records.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        IBranchCompliance compliance = await jurisdiction.IsSwissAsync(cancellationToken).ConfigureAwait(false) ? new SwissBranchCompliance() : new ItalianBranchCompliance();
        return compliance.Letterhead(branch);
    }
}
