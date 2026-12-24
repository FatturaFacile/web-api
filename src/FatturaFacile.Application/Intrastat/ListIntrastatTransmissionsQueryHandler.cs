// <copyright file="ListIntrastatTransmissionsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Intrastat;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Intrastat;

/// <summary>Handles <see cref="ListIntrastatTransmissionsQuery"/>.</summary>
/// <param name="store">The declarations.</param>
/// <param name="transmissions">The transmissions.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListIntrastatTransmissionsQueryHandler(IntrastatDeclarationStore store, IRepository<IntrastatTransmission> transmissions, IMapper mapper)
    : IRequestHandler<ListIntrastatTransmissionsQuery, IReadOnlyList<IntrastatTransmissionDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<IntrastatTransmissionDto>> Handle(ListIntrastatTransmissionsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<IntrastatTransmissionDto>> HandleCoreAsync(ListIntrastatTransmissionsQuery request, CancellationToken cancellationToken)
    {
        var declaration = await store.RequireAsync(request.DeclarationId, cancellationToken).ConfigureAwait(false);
        var rows = await transmissions.ListAsync(t => t.DeclarationId == declaration.Id, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderByDescending(t => t.AttemptedAt).ThenByDescending(t => t.Id).Select(mapper.Map<IntrastatTransmissionDto>)];
    }
}
