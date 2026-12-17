// <copyright file="ListMachinesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProductionMasterData.Machines;

/// <summary>Lists the machines.</summary>
/// <param name="machines">The machines.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListMachinesQueryHandler(IRepository<ManufacturingMachine> machines, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListMachinesQuery, GridResult<MachineDto>>
{
    private static readonly GridColumnMap<ManufacturingMachine> Columns = new GridColumnMap<ManufacturingMachine>()
        .Add("id", x => x.Id)
        .Add("machine_code", x => x.MachineCode)
        .Add("name", x => x.Name)
        .Add("status", x => x.Status)
        .Add("created_at", x => x.CreatedAt);

    /// <inheritdoc/>
    public Task<GridResult<MachineDto>> Handle(ListMachinesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<MachineDto>> HandleCoreAsync(ListMachinesQuery request, CancellationToken cancellationToken)
    {
        var selection = machines.Query();
        if (!string.IsNullOrEmpty(request.WorkCenterId))
        {
            var centerId = Guid.TryParse(request.WorkCenterId, out var parsed) ? parsed : Guid.Empty;
            selection = selection.Where(m => m.WorkCenterId == centerId);
        }

        if (!string.IsNullOrEmpty(request.Status))
        {
            selection = selection.Where(m => m.Status == request.Status);
        }

        var result = await gridQuery.ExecuteAsync(selection.OrderBy(m => m.MachineCode), Columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(mapper.Map<MachineDto>);
    }
}
