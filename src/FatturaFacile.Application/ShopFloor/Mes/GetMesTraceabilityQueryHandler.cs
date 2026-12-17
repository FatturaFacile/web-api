// <copyright file="GetMesTraceabilityQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Mes;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ShopFloor.Mes;

/// <summary>Gathers the intervals, declarations, scraps and consumed lots of a phase.</summary>
/// <param name="phases">The phases.</param>
/// <param name="logs">The logs.</param>
/// <param name="declarations">The declarations.</param>
/// <param name="consumptions">The consumptions.</param>
/// <param name="items">The items.</param>
/// <param name="views">The views.</param>
public sealed class GetMesTraceabilityQueryHandler(
    IRepository<ManufacturingMesPhase> phases,
    IRepository<ManufacturingMesTimeLog> logs,
    IRepository<ManufacturingMesDeclaration> declarations,
    IRepository<ManufacturingMesConsumption> consumptions,
    IRepository<ManufacturingItem> items,
    MesPhaseViewFactory views) : IRequestHandler<GetMesTraceabilityQuery, MesTraceabilityDto>
{
    /// <inheritdoc/>
    public Task<MesTraceabilityDto> Handle(GetMesTraceabilityQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static MesIntervalDto Interval(ManufacturingMesTimeLog log) => new()
    {
        Category = MesWire.ToWire(log.Category),
        OperatorId = log.OperatorId,
        MachineAttended = log.MachineAttended,
        SuspensionReason = log.SuspensionReason is { } reason ? MesWire.ToWire(reason) : null,
        StartedAt = log.StartedAt,
        EndedAt = log.EndedAt,
    };

    private static MesDeclarationDto Declaration(ManufacturingMesDeclaration declared) => new()
    {
        Id = declared.Id,
        OperatorId = declared.OperatorId,
        GoodQuantity = declared.GoodQuantity,
        ScrapQuantity = declared.ScrapQuantity,
        DeclaredAt = declared.DeclaredAt,
    };

    private static MesScrapDto Scrap(ManufacturingMesDeclaration declared) => new()
    {
        ProductionDeclarationId = declared.Id,
        Quantity = declared.ScrapQuantity,
        DefectReason = MesWire.ToWire(declared.DefectReason!.Value),
        Note = declared.Note,
    };

    private static MesMaterialDto Material(ManufacturingMesConsumption consumed, string? itemCode) => new()
    {
        Id = consumed.Id,
        MfgItemId = consumed.ItemId,
        ItemCode = itemCode,
        LotCode = consumed.LotCode,
        Quantity = consumed.Quantity,
        OperatorId = consumed.OperatorId,
        ConsumedAt = consumed.ConsumedAt,
    };

    private async Task<MesTraceabilityDto> HandleCoreAsync(GetMesTraceabilityQuery request, CancellationToken cancellationToken)
    {
        var phase = await phases.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw ShopFloorErrors.PhaseNotFound();
        var intervals = await logs.ListAsync(l => l.PhaseId == request.Id, cancellationToken).ConfigureAwait(false);
        var declared = (await declarations.ListAsync(d => d.PhaseId == request.Id, cancellationToken).ConfigureAwait(false)).OrderBy(d => d.DeclaredAt).ToList();
        var consumed = (await consumptions.ListAsync(c => c.PhaseId == request.Id, cancellationToken).ConfigureAwait(false)).OrderBy(c => c.ConsumedAt).ToList();
        var itemIds = consumed.Select(c => c.ItemId).Distinct().ToList();
        var codes = (await items.ListAsync(i => itemIds.Contains(i.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(i => i.Id, i => i.ItemCode);

        return new()
        {
            Phase = (await views.ForPhasesAsync([phase], cancellationToken).ConfigureAwait(false))[0],
            Intervals = [.. intervals.OrderBy(l => l.StartedAt).Select(Interval)],
            Declarations = [.. declared.Select(Declaration)],
            Scraps = [.. declared.Where(d => d.ScrapQuantity > 0m && d.DefectReason is not null).Select(Scrap)],
            Materials = [.. consumed.Select(c => Material(c, codes.GetValueOrDefault(c.ItemId)))],
        };
    }
}
