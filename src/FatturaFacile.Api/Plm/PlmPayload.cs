// <copyright file="PlmPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Plm.Compliance;
using FatturaFacile.Application.Plm.Revisions;
using FluentValidation;

namespace FatturaFacile.Api.Plm;

/// <summary>Reads the bodies of the PLM forms, keeping the difference between a missing and a null field.</summary>
public static class PlmPayload
{
    /// <summary>Reads the body of CreateRevisionCommand.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateRevisionCommand> RevisionAsync(JsonElement body, IValidator<CreateRevisionCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = Fields(reader, body, new CreateRevisionCommand { MfgItemId = reader.ReadGuid(body, "mfg_item_id") });
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of UpdateRevisionCommand.</summary>
    /// <param name="id">The record.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateRevisionCommand> RevisionChangeAsync(Guid id, JsonElement body, IValidator<UpdateRevisionCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = Fields(reader, body, new UpdateRevisionCommand { Id = id });
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of UpdateRevisionComplianceCommand.</summary>
    /// <param name="id">The record.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateRevisionComplianceCommand> ComplianceAsync(Guid id, JsonElement body, IValidator<UpdateRevisionComplianceCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var entries = reader.ReadArray(body, "checklist_items_json");
        var command = new UpdateRevisionComplianceCommand
        {
            Id = id,
            StrategyCode = reader.ReadString(body, "strategy_code"),
            DossierCode = reader.ReadString(body, "dossier_code"),
            MachineryDirectiveRef = reader.ReadString(body, "machinery_directive_ref"),
            CeDeclarationStatus = reader.ReadString(body, "ce_declaration_status"),
            UkcaDeclarationStatus = reader.ReadString(body, "ukca_declaration_status"),
            OmacchMraChEuCompliant = reader.ReadBoolean(body, "omacch_mra_ch_eu_compliant"),
            RohsAndReachCompliant = reader.ReadBoolean(body, "rohs_and_reach_compliant"),
            ConflictMineralsCompliant = reader.ReadBoolean(body, "conflict_minerals_compliant"),
            TechnicalFileRef = reader.ReadString(body, "technical_file_ref"),
            ChecklistItemsJson = Checklist(reader, entries),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static Optional<IReadOnlyList<ChecklistEntryInput>?> Checklist(JsonFieldReader reader, Optional<IReadOnlyList<JsonElement>?> entries)
    {
        if (!entries.HasValue)
        {
            return default;
        }

        IReadOnlyList<ChecklistEntryInput>? lines = entries.Value is null ? null : [.. entries.Value.Select((line, index) => Entry(reader, line, index))];
        return new Optional<IReadOnlyList<ChecklistEntryInput>?>(lines);
    }

    private static ChecklistEntryInput Entry(JsonFieldReader reader, JsonElement line, int index)
    {
        var prefix = string.Create(CultureInfo.InvariantCulture, $"checklist_items_json.{index}.");
        return new ChecklistEntryInput
        {
            Code = reader.ReadString(line, "code", prefix + "code"),
            Regulation = reader.ReadString(line, "regulation", prefix + "regulation"),
            Status = reader.ReadString(line, "status", prefix + "status"),
        };
    }

    private static T Fields<T>(JsonFieldReader reader, JsonElement body, T command)
        where T : RevisionFields =>
        command with
        {
            Revision = reader.ReadString(body, "revision"),
            ParentRevisionId = reader.ReadGuid(body, "parent_revision_id"),
            EngineeringPartNumber = reader.ReadString(body, "engineering_part_number"),
            Description = reader.ReadString(body, "description"),
            LifecycleState = reader.ReadString(body, "lifecycle_state"),
            EbomStructureJson = reader.ReadStructure(body, "ebom_structure_json"),
            MbomId = reader.ReadGuid(body, "mbom_id"),
            RoutingId = reader.ReadGuid(body, "routing_id"),
            CadDrawingPdfAndStepFileIds = reader.ReadStructure(body, "cad_drawing_pdf_and_step_file_ids"),
            RohsAndReachCompliant = reader.ReadBoolean(body, "rohs_and_reach_compliant"),
            ConflictMineralsCompliant = reader.ReadBoolean(body, "conflict_minerals_compliant"),
            TechnicalFileRef = reader.ReadString(body, "technical_file_ref"),
            ChangeSummary = reader.ReadString(body, "change_summary"),
            EffectiveFrom = reader.ReadDateOnly(body, "effective_from"),
        };
}
