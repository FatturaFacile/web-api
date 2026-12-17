// <copyright file="UpdateMachineCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProductionMasterData.Machines;

/// <summary>Changes a machine.</summary>
/// <param name="machines">The machines.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class UpdateMachineCommandHandler(IRepository<ManufacturingMachine> machines, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<UpdateMachineCommand, MachineDto>
{
    /// <inheritdoc/>
    public Task<MachineDto> Handle(UpdateMachineCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<MachineDto> HandleCoreAsync(UpdateMachineCommand request, CancellationToken cancellationToken)
    {
        var machine = await machines.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw MasterDataErrors.MachineNotFound();
        MachineRules.Apply(machine, request);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<MachineDto>(machine);
    }
}
