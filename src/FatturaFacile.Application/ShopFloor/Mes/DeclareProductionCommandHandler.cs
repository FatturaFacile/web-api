// <copyright file="DeclareProductionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Mes;
using FatturaFacile.Application.ProductionOrders.Common;
using FatturaFacile.Domain.Enums;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ShopFloor.Mes;

/// <summary>Declares good and scrapped pieces.</summary>
/// <param name="runner">The runner.</param>
/// <param name="declarations">The declarations.</param>
public sealed class DeclareProductionCommandHandler(
    MesPhaseRunner runner,
    IRepository<ManufacturingMesDeclaration> declarations) : IRequestHandler<DeclareProductionCommand, MesPhaseDto>
{
    /// <inheritdoc/>
    public Task<MesPhaseDto> Handle(DeclareProductionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private Task<MesPhaseDto> HandleCoreAsync(DeclareProductionCommand request, CancellationToken cancellationToken) =>
        runner.RunAsync(request, MesAction.DeclareProduction, () => ApplyAsync(request, cancellationToken), cancellationToken);

    private async Task<ManufacturingMesPhase> ApplyAsync(DeclareProductionCommand request, CancellationToken cancellationToken)
    {
        var phase = await runner.RequireAsync(request, request.Id, MesAction.DeclareProduction, cancellationToken).ConfigureAwait(false);
        var at = await runner.EffectiveAtAsync(request, phase, cancellationToken).ConfigureAwait(false);
        var scrap = ProductionAmounts.Quantity(request.ScrapQuantity.Value ?? 0m);
        await declarations.AddAsync(
            new ManufacturingMesDeclaration
            {
                PhaseId = phase.Id,
                OperatorId = phase.OperatorId,
                GoodQuantity = ProductionAmounts.Quantity(request.GoodQuantity.Value ?? 0m),
                ScrapQuantity = scrap,
                DefectReason = scrap > 0m && MesWire.TryParse(request.DefectReason.Value, out MesDefectReason defect) ? defect : null,
                Note = scrap > 0m ? request.Note.Value : null,
                DeclaredAt = at,
            },
            cancellationToken).ConfigureAwait(false);
        runner.Save(phase);
        return phase;
    }
}
