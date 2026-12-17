// <copyright file="ReviseBomWithChangeCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.ProductionMasterData.Boms;
using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.ProductionMasterData.BomEngineering;

/// <summary>Validates <see cref="ReviseBomWithChangeCommand"/>.</summary>
public sealed class ReviseBomWithChangeCommandValidator : AbstractValidator<ReviseBomWithChangeCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ReviseBomWithChangeCommandValidator"/> class.</summary>
    /// <param name="references">The item lookups.</param>
    /// <param name="boms">The revisions.</param>
    public ReviseBomWithChangeCommandValidator(BomReferences references, IRepository<BillOfMaterials> boms)
    {
        this.Check((command, failures) =>
        {
            var revising = command.SourceBomId.Value is not null;
            ContractRules.Text(failures, "title", command.Title, Presence.Optional, 200);
            ContractRules.Text(failures, "reason", command.Reason, revising ? Presence.Required : Presence.Optional, 1000);
            ContractRules.Text(failures, "new_revision", command.NewRevision, Presence.Optional, 20);
            if (!revising)
            {
                _ = ContractRules.Filled(failures, "mfg_item_id", command.MfgItemId, Presence.Required);
                ContractRules.Text(failures, "name", command.Name, Presence.Required, 200);
                BomRules.CheckHeader(failures, command);
            }

            if (command.Components.Value is { } lines)
            {
                BomRules.CheckLines(failures, lines, changes: revising);
            }
            else if (!revising)
            {
                ContractRules.Add(failures, "components", "The components field is required.");
            }
        });
        this.CheckLookups(async (command, failures, cancellationToken) =>
        {
            var source = command.SourceBomId.Value;
            if (source is { } id && !await boms.AnyAsync(b => b.Id == id, cancellationToken).ConfigureAwait(false))
            {
                MasterDataRules.Invalid(failures, "source_bom_id");
            }

            await references.CheckAsync(failures, source is null ? command.MfgItemId.Value : null, command.Components.Value, cancellationToken).ConfigureAwait(false);
        });
    }
}
