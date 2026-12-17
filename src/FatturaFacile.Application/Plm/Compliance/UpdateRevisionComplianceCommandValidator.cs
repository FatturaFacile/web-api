// <copyright file="UpdateRevisionComplianceCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Plm.Compliance;

/// <summary>Validates the dossier.</summary>
public sealed class UpdateRevisionComplianceCommandValidator : AbstractValidator<UpdateRevisionComplianceCommand>
{
    private const int MaxEntries = 200;

    /// <summary>Initializes a new instance of the <see cref="UpdateRevisionComplianceCommandValidator"/> class.</summary>
    public UpdateRevisionComplianceCommandValidator()
    {
        this.Check((command, failures) =>
        {
            ContractRules.Text(failures, "strategy_code", command.StrategyCode, Presence.RequiredWhenSent, 60);
            ContractRules.Text(failures, "dossier_code", command.DossierCode, Presence.Optional, 60);
            ContractRules.Text(failures, "machinery_directive_ref", command.MachineryDirectiveRef, Presence.Optional, 120);
            ContractRules.Text(failures, "ce_declaration_status", command.CeDeclarationStatus, Presence.RequiredWhenSent, 24);
            ContractRules.Text(failures, "ukca_declaration_status", command.UkcaDeclarationStatus, Presence.RequiredWhenSent, 24);
            ContractRules.Text(failures, "technical_file_ref", command.TechnicalFileRef, Presence.Optional, 120);
            _ = ContractRules.Filled(failures, "omacch_mra_ch_eu_compliant", command.OmacchMraChEuCompliant, Presence.RequiredWhenSent);
            _ = ContractRules.Filled(failures, "rohs_and_reach_compliant", command.RohsAndReachCompliant, Presence.RequiredWhenSent);
            _ = ContractRules.Filled(failures, "conflict_minerals_compliant", command.ConflictMineralsCompliant, Presence.RequiredWhenSent);
            var entries = command.ChecklistItemsJson.Value ?? [];
            if (entries.Count > MaxEntries)
            {
                ContractRules.Add(failures, "checklist_items_json", "The checklist items json field must not have more than 200 items.");
                return;
            }

            for (var index = 0; index < entries.Count; index++)
            {
                var prefix = string.Create(CultureInfo.InvariantCulture, $"checklist_items_json.{index}.");
                ContractRules.Text(failures, prefix + "code", entries[index].Code, Presence.Required, 80);
                ContractRules.Text(failures, prefix + "regulation", entries[index].Regulation, Presence.Optional, 120);
                ContractRules.Text(failures, prefix + "status", entries[index].Status, Presence.Required, 24);
            }
        });
    }
}
