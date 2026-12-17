// <copyright file="CreateEngineeringChangeCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.ProductionMasterData.Boms;
using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.ProductionMasterData.EngineeringChanges;

/// <summary>Validates <see cref="CreateEngineeringChangeCommand"/>.</summary>
public sealed class CreateEngineeringChangeCommandValidator : AbstractValidator<CreateEngineeringChangeCommand>
{
    private static readonly string[] ChangeTypes = ["bom_change", "component_substitution", "quantity_change"];

    /// <summary>Initializes a new instance of the <see cref="CreateEngineeringChangeCommandValidator"/> class.</summary>
    /// <param name="references">The item lookups.</param>
    /// <param name="boms">The revisions.</param>
    /// <param name="clock">The clock.</param>
    public CreateEngineeringChangeCommandValidator(BomReferences references, IRepository<BillOfMaterials> boms, IDateTimeProvider clock)
    {
        this.Check((command, failures) =>
        {
            _ = ContractRules.Filled(failures, "bom_id", command.BomId, Presence.Required);
            ContractRules.Text(failures, "title", command.Title, Presence.Required, 200);
            ContractRules.Text(failures, "reason", command.Reason, Presence.Required, 5000);
            ContractRules.Text(failures, "description", command.Description, Presence.Optional, 5000);
            ContractRules.OneOf(failures, "change_type", command.ChangeType, Presence.Optional, ChangeTypes);
            ContractRules.Text(failures, "new_revision", command.NewRevision, Presence.Optional, 20);
            if (command.EffectiveDate.Value < DateOnly.FromDateTime(clock.UtcNow))
            {
                ContractRules.Add(failures, "effective_date", "The effective date field must be a date after or equal to today.");
            }

            if (command.Components.Value is { Count: > 0 } lines)
            {
                BomRules.CheckLines(failures, lines, changes: true);
            }
            else
            {
                ContractRules.Add(failures, "components", "The components field is required.");
            }
        });
        this.CheckLookups(async (command, failures, cancellationToken) =>
        {
            if (command.BomId.Value is { } id && !await boms.AnyAsync(b => b.Id == id, cancellationToken).ConfigureAwait(false))
            {
                MasterDataRules.Invalid(failures, "bom_id");
            }

            await references.CheckAsync(failures, itemId: null, command.Components.Value, cancellationToken).ConfigureAwait(false);
        });
    }
}
