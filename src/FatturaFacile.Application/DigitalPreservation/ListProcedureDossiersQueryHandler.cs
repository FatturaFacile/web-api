// <copyright file="ListProcedureDossiersQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.DigitalPreservation;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DigitalPreservation;

/// <summary>Lists the versions of the procedure dossier, the newest first.</summary>
/// <param name="dossiers">The dossiers.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListProcedureDossiersQueryHandler(IRepository<PreservationProcedureDossier> dossiers, IMapper mapper)
    : IRequestHandler<ListProcedureDossiersQuery, IReadOnlyList<ProcedureDossierDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<ProcedureDossierDto>> Handle(ListProcedureDossiersQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<ProcedureDossierDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var rows = await dossiers.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderByDescending(d => d.Version).Select(mapper.Map<ProcedureDossierDto>)];
    }
}
