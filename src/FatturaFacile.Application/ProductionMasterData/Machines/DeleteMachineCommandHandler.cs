// <copyright file="DeleteMachineCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProductionMasterData.Machines;

/// <summary>Deletes a machine no routing operation prefers.</summary>
/// <param name="machines">The machines.</param>
/// <param name="operations">The routing operations.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteMachineCommandHandler(
    IRepository<ManufacturingMachine> machines,
    IRepository<ManufacturingOperation> operations,
    IUnitOfWork unitOfWork) : IRequestHandler<DeleteMachineCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteMachineCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteMachineCommand request, CancellationToken cancellationToken)
    {
        var machine = await machines.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw MasterDataErrors.MachineNotFound();
        var id = machine.Id;
        if (await operations.AnyAsync(o => o.MachineCenterId == id, cancellationToken).ConfigureAwait(false))
        {
            throw MasterDataErrors.MachineInUse();
        }

        machines.Remove(machine);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
