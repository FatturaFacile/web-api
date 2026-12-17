// <copyright file="ImportCadBomCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Plm;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.Plm.CadImports;

/// <summary>Validates an import.</summary>
public sealed class ImportCadBomCommandValidator : AbstractValidator<ImportCadBomCommand>
{
    private static readonly string[] Formats = ["xml", "csv", "step", "stp"];

    /// <summary>Initializes a new instance of the <see cref="ImportCadBomCommandValidator"/> class.</summary>
    public ImportCadBomCommandValidator()
    {
        this.Check((command, failures) =>
        {
            ContractRules.OneOf(failures, "cad_source_system", command.CadSourceSystem, Presence.Required, PlmVocabulary.CadSourceSystems);
            ContractRules.Text(failures, "product_code", command.ProductCode, Presence.Required, 50);
            ContractRules.Text(failures, "revision_code", command.RevisionCode, Presence.RequiredWhenSent, 20);
            ContractRules.Text(failures, "bom_name", command.BomName, Presence.Optional, 160);
            ContractRules.Text(failures, "raw_payload", command.RawPayload, Presence.Optional, 500000);
            if (command.PayloadFormat.Value is not null)
            {
                ContractRules.OneOf(failures, "payload_format", command.PayloadFormat, Presence.Optional, Formats);
            }

            CheckParts(failures, command.Parts.Value ?? []);
            if (command.CadAttachments.Value is { } attachments && (attachments.ValueKind != JsonValueKind.Array || attachments.GetArrayLength() > 20))
            {
                ContractRules.Add(failures, "cad_attachments", "The cad attachments field must be a list of at most 20 items.");
            }
        });
    }

    private static void CheckParts(ICollection<ValidationFailure> failures, IReadOnlyList<CadPartInput> parts)
    {
        if (parts.Count > CadPartRules.MaxParts)
        {
            ContractRules.Add(failures, "parts", "The parts field must not have more than 500 items.");
            return;
        }

        for (var index = 0; index < parts.Count; index++)
        {
            var part = parts[index];
            var prefix = string.Create(CultureInfo.InvariantCulture, $"parts.{index}.");
            ContractRules.Text(failures, prefix + "item_code", part.ItemCode, Presence.Required, 50);
            ContractRules.Text(failures, prefix + "name", part.Name, Presence.Optional, 160);
            ContractRules.Text(failures, prefix + "uom", part.Uom, Presence.Optional, 20);
            ContractRules.Text(failures, prefix + "parent_code", part.ParentCode, Presence.Optional, 50);
            ContractRules.Text(failures, prefix + "drawing_number", part.DrawingNumber, Presence.Optional, 80);
            if (part.Quantity.Value is not > 0m)
            {
                ContractRules.Add(failures, prefix + "quantity", "The quantity field must be greater than 0.");
            }

            if (part.UnitCost.Value < 0m)
            {
                ContractRules.Add(failures, prefix + "unit_cost", "The unit cost field must be at least 0.");
            }

            if (part.Level.Value is < 1 or > 25)
            {
                ContractRules.Add(failures, prefix + "level", "The level field must be between 1 and 25.");
            }
        }
    }
}
