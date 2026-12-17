// <copyright file="GetMachineQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProductionMasterData.Machines;

/// <summary>Reads a machine.</summary>
/// <param name="machines">The machines.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetMachineQueryHandler(IRepository<ManufacturingMachine> machines, IMapper mapper)
    : IRequestHandler<GetMachineQuery, MachineDto>
{
    /// <inheritdoc/>
    public Task<MachineDto> Handle(GetMachineQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<MachineDto> HandleCoreAsync(GetMachineQuery request, CancellationToken cancellationToken) =>
        mapper.Map<MachineDto>(await machines.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw MasterDataErrors.MachineNotFound());
}
