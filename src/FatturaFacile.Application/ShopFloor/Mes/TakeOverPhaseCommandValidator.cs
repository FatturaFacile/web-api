// <copyright file="TakeOverPhaseCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.ShopFloor.Mes;

/// <summary>Validates <see cref="TakeOverPhaseCommand"/>.</summary>
public sealed class TakeOverPhaseCommandValidator : AbstractValidator<TakeOverPhaseCommand>
{
    /// <summary>Initializes a new instance of the <see cref="TakeOverPhaseCommandValidator"/> class.</summary>
    /// <param name="operations">The operations.</param>
    /// <param name="machines">The machines.</param>
    /// <param name="members">The members.</param>
    public TakeOverPhaseCommandValidator(IRepository<ProductionOrderOperation> operations, IRepository<ManufacturingMachine> machines, TenantMemberLookup members)
    {
        this.Check<TakeOverPhaseCommand>((command, failures) =>
        {
            MesCommandRules.Check(command, failures);
            _ = ContractRules.Filled(failures, "production_order_operation_id", command.ProductionOrderOperationId, Presence.Required);
            _ = ContractRules.Filled(failures, "operator_id", command.OperatorId, Presence.Required);
        });
        this.CheckLookups<TakeOverPhaseCommand>(async (command, failures, cancellationToken) =>
        {
            if (command.ProductionOrderOperationId.Value is { } operationId && !await operations.AnyAsync(o => o.Id == operationId, cancellationToken).ConfigureAwait(false))
            {
                MasterDataRules.Invalid(failures, "production_order_operation_id");
            }

            if (command.OperatorId.Value is { } operatorId && !await members.ExistsAsync(operatorId, cancellationToken).ConfigureAwait(false))
            {
                MasterDataRules.Invalid(failures, "operator_id");
            }

            if (command.MachineId.Value is { } machineId && !await machines.AnyAsync(m => m.Id == machineId, cancellationToken).ConfigureAwait(false))
            {
                MasterDataRules.Invalid(failures, "machine_id");
            }
        });
    }
}
