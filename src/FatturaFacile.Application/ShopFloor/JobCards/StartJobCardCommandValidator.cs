// <copyright file="StartJobCardCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.ShopFloor.JobCards;

/// <summary>Validates <see cref="StartJobCardCommand"/>.</summary>
public sealed class StartJobCardCommandValidator : AbstractValidator<StartJobCardCommand>
{
    /// <summary>Initializes a new instance of the <see cref="StartJobCardCommandValidator"/> class.</summary>
    /// <param name="operations">The operations.</param>
    /// <param name="machines">The machines.</param>
    /// <param name="members">The tenant members.</param>
    public StartJobCardCommandValidator(IRepository<ProductionOrderOperation> operations, IRepository<ManufacturingMachine> machines, TenantMemberLookup members)
    {
        this.Check<StartJobCardCommand>((command, failures) => _ = ContractRules.Filled(failures, "production_order_operation_id", command.ProductionOrderOperationId, Presence.Required));
        this.CheckLookups<StartJobCardCommand>(async (command, failures, cancellationToken) =>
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
