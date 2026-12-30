// <copyright file="GetSdsAudienceQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DangerousGoods;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>Handles <see cref="GetSdsAudienceQuery"/>: who publishing the revision would send it to.</summary>
/// <param name="revisions">The revisions.</param>
/// <param name="dispatcher">The dispatcher.</param>
public sealed class GetSdsAudienceQueryHandler(IRepository<SdsDocumentRevision> revisions, SdsDispatcher dispatcher)
    : IRequestHandler<GetSdsAudienceQuery, SdsAudienceDto>
{
    /// <inheritdoc/>
    public Task<SdsAudienceDto> Handle(GetSdsAudienceQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SdsAudienceDto> HandleCoreAsync(GetSdsAudienceQuery request, CancellationToken cancellationToken)
    {
        var revision = await revisions.GetByIdAsync(request.RevisionId, cancellationToken).ConfigureAwait(false) ?? throw DangerousGoodsErrors.NotFound("dg_sds_revision_not_found");
        var audience = await dispatcher.AudienceOfAsync(revision, cancellationToken).ConfigureAwait(false);
        return new SdsAudienceDto(audience.EligibleCustomers, audience.Reached.Count, [.. audience.Reached.Select(c => c.Id)]);
    }
}
