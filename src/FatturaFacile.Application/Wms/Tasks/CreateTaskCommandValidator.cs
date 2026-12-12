// <copyright file="CreateTaskCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Wms;
using FluentValidation;

namespace FatturaFacile.Application.Wms.Tasks;

/// <summary>
/// Validates <see cref="CreateTaskCommand"/>.
/// </summary>
public sealed class CreateTaskCommandValidator : AbstractValidator<CreateTaskCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CreateTaskCommandValidator"/> class.
    /// </summary>
    /// <param name="lookups">The checks that need the database.</param>
    public CreateTaskCommandValidator(TaskLookups lookups)
    {
        ArgumentNullException.ThrowIfNull(lookups);
        this.Check((command, failures) =>
        {
            _ = ContractRules.Filled(failures, "warehouse_id", command.WarehouseId, Presence.Required);
            ContractRules.OneOf(failures, "task_type", command.TaskType, Presence.Required, WmsTaskTypes.All);
            TaskRules.Check(failures, command, Presence.Required);
        });
        this.CheckLookups(async (command, failures, cancellationToken) =>
        {
            await lookups.CheckWarehouseAsync(failures, command.WarehouseId.Value, cancellationToken).ConfigureAwait(false);
            await lookups.CheckAsync(failures, command, cancellationToken).ConfigureAwait(false);
        });
    }
}
