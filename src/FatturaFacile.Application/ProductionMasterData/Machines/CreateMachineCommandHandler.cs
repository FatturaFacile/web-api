// <copyright file="CreateMachineCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProductionMasterData.Machines;

/// <summary>Creates a machine.</summary>
/// <param name="machines">The machines.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CreateMachineCommandHandler(IRepository<ManufacturingMachine> machines, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<CreateMachineCommand, MachineDto>
{
    /// <inheritdoc/>
    public Task<MachineDto> Handle(CreateMachineCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<MachineDto> HandleCoreAsync(CreateMachineCommand request, CancellationToken cancellationToken)
    {
        var machine = new ManufacturingMachine();
        MachineRules.Apply(machine, request);
        await machines.AddAsync(machine, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<MachineDto>(machine);
    }
}
