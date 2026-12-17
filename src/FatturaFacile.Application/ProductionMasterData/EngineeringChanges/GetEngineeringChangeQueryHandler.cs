// <copyright file="GetEngineeringChangeQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProductionMasterData.EngineeringChanges;

/// <summary>Reads an engineering change.</summary>
/// <param name="changes">The changes.</param>
/// <param name="workflow">The description.</param>
public sealed class GetEngineeringChangeQueryHandler(IRepository<ManufacturingEngineeringChange> changes, EngineeringChangeWorkflow workflow)
    : IRequestHandler<GetEngineeringChangeQuery, EngineeringChangeDto>
{
    /// <inheritdoc/>
    public Task<EngineeringChangeDto> Handle(GetEngineeringChangeQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<EngineeringChangeDto> HandleCoreAsync(GetEngineeringChangeQuery request, CancellationToken cancellationToken) =>
        workflow.Describe(await changes.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw BomEngineeringErrors.ChangeNotFound());
}
