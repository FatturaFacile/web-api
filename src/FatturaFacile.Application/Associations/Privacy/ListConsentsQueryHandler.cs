// <copyright file="ListConsentsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Privacy;

/// <summary>Handles <see cref="ListConsentsQuery"/>.</summary>
/// <param name="gate">The capability gate.</param>
/// <param name="consents">The consents.</param>
/// <param name="grid">The grid engine.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="protector">The field protection.</param>
public sealed class ListConsentsQueryHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationConsent> consents,
    IGridQuery grid,
    IMapper mapper,
    ISecretProtector protector)
    : IRequestHandler<ListConsentsQuery, GridResult<ConsentDto>>
{
    private static readonly GridColumnMap<AssociationConsent> Columns = new GridColumnMap<AssociationConsent>()
        .Add("purpose", x => x.Purpose)
        .Add("method", x => x.Method)
        .Add("given_at", x => x.GivenAt)
        .Add("withdrawn_at", x => x.WithdrawnAt);

    /// <inheritdoc/>
    public Task<GridResult<ConsentDto>> Handle(ListConsentsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<ConsentDto>> HandleCoreAsync(ListConsentsQuery request, CancellationToken cancellationToken)
    {
        await gate.RequirePrivacyAsync(cancellationToken).ConfigureAwait(false);
        var source = consents.Query();
        if (request.MemberId is { } memberId)
        {
            source = source.Where(c => c.MemberId == memberId);
        }

        if (request.ActivityId is { } activityId)
        {
            source = source.Where(c => c.ActivityId == activityId);
        }

        var result = await grid.ExecuteAsync(
            source.OrderByDescending(c => c.GivenAt).ThenByDescending(c => c.Id),
            Columns,
            request.Grid,
            page => page,
            cancellationToken).ConfigureAwait(false);
        return result.Map(c => mapper.Map<ConsentDto>(c) with { Proof = protector.Reveal(c.ProofProtected) });
    }
}
