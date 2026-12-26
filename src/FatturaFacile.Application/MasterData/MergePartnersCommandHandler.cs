// <copyright file="MergePartnersCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.MasterData;

/// <summary>Handles <see cref="MergePartnersCommand"/>.</summary>
/// <param name="merger">The merger.</param>
/// <param name="partners">The partners.</param>
public sealed class MergePartnersCommandHandler(PartnerMerger merger, PartnerDirectory partners)
    : IRequestHandler<MergePartnersCommand, IReadOnlyList<MergeAuditDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<MergeAuditDto>> Handle(MergePartnersCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<MergeAuditDto>> HandleCoreAsync(MergePartnersCommand request, CancellationToken cancellationToken)
    {
        var ids = request.AllPartnerIds();
        if (request.SurvivorPartnerId is { } survivor && survivor != ids[0])
        {
            throw MdmErrors.SurvivorInvalid();
        }

        var records = await merger.MergeAsync(ids[0], [.. ids.Skip(1)], request.FieldResolutions, cancellationToken).ConfigureAwait(false);
        return await partners.AuditsAsync(records, cancellationToken).ConfigureAwait(false);
    }
}
