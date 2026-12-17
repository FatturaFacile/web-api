// <copyright file="PlmChangeOrderPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Plm.ChangeOrders;
using FluentValidation;

namespace FatturaFacile.Api.Plm;

/// <summary>Reads the bodies of the change order forms.</summary>
public static class PlmChangeOrderPayload
{
    /// <summary>Reads a new change order.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellationToken.</param>
    /// <returns>The command.</returns>
    public static Task<CreateChangeOrderCommand> CreateAsync(JsonElement body, IValidator<CreateChangeOrderCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        return reader.EnsureTypesAsync(Fields(reader, body, new CreateChangeOrderCommand()), validator, cancellationToken);
    }

    /// <summary>Reads the changes of an order.</summary>
    /// <param name="id">The id.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellationToken.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateChangeOrderCommand> UpdateAsync(Guid id, JsonElement body, IValidator<UpdateChangeOrderCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        return reader.EnsureTypesAsync(Fields(reader, body, new UpdateChangeOrderCommand { Id = id }), validator, cancellationToken);
    }

    /// <summary>Reads a decision.</summary>
    /// <param name="id">The id.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellationToken.</param>
    /// <returns>The command.</returns>
    public static Task<DecideChangeOrderCommand> DecideAsync(Guid id, JsonElement body, IValidator<DecideChangeOrderCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new DecideChangeOrderCommand { Id = id, Decision = reader.ReadString(body, "decision"), Comment = reader.ReadString(body, "comment") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a departmental sign-off.</summary>
    /// <param name="id">The id.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellationToken.</param>
    /// <returns>The command.</returns>
    public static Task<SignOffDepartmentCommand> SignOffAsync(Guid id, JsonElement body, IValidator<SignOffDepartmentCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SignOffDepartmentCommand
        {
            Id = id,
            Department = reader.ReadString(body, "department"),
            Decision = reader.ReadString(body, "decision"),
            Comment = reader.ReadString(body, "comment"),
            ActorRole = reader.ReadString(body, "actor_role"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the requested stage.</summary>
    /// <param name="id">The id.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellationToken.</param>
    /// <returns>The command.</returns>
    public static Task<AdvanceChangeOrderStageCommand> AdvanceAsync(Guid id, JsonElement body, IValidator<AdvanceChangeOrderStageCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new AdvanceChangeOrderStageCommand { Id = id, WorkflowStage = reader.ReadString(body, "workflow_stage") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the cutover options, all optional.</summary>
    /// <param name="id">The id.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellationToken.</param>
    /// <returns>The command.</returns>
    public static Task<ExecuteCutoverCommand> CutoverAsync(Guid id, JsonElement? body, IValidator<ExecuteCutoverCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ExecuteCutoverCommand { Id = id };
        if (body is { ValueKind: JsonValueKind.Object } sent)
        {
            command = command with
            {
                ForceImmediateSafetyCutover = reader.ReadBoolean(sent, "force_immediate_safety_cutover"),
                LotSerialCutoverCode = reader.ReadString(sent, "lot_serial_cutover_code"),
            };
        }

        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static T Fields<T>(JsonFieldReader reader, JsonElement body, T command)
        where T : ChangeOrderFields =>
        command with
        {
            Code = reader.ReadString(body, "code"),
            Title = reader.ReadString(body, "title"),
            Reason = reader.ReadString(body, "reason"),
            ChangeType = reader.ReadString(body, "change_type"),
            Priority = reader.ReadString(body, "priority"),
            ChangeReason = reader.ReadString(body, "change_reason"),
            IsSafetyImmediateCutover = reader.ReadBoolean(body, "is_safety_immediate_cutover"),
            ExistingStockDispositionRule = reader.ReadString(body, "existing_stock_disposition_rule"),
            EffectiveDateOrLotCutover = reader.ReadString(body, "effective_date_or_lot_cutover"),
            LotSerialCutoverCode = reader.ReadString(body, "lot_serial_cutover_code"),
            EffectiveDate = reader.ReadDateOnly(body, "effective_date"),
            Notes = reader.ReadString(body, "notes"),
            Approvers = reader.ReadStringList(body, "approvers"),
            AffectedItems = Lines(reader.ReadArray(body, "affected_items"), "affected_items", (line, prefix) => new AffectedItemInput
            {
                MfgItemId = reader.ReadGuid(line, "mfg_item_id", prefix + "mfg_item_id"),
                ToRevision = reader.ReadString(line, "to_revision", prefix + "to_revision"),
                ChangeSummary = reader.ReadString(line, "change_summary", prefix + "change_summary"),
                DispositionRule = reader.ReadString(line, "disposition_rule", prefix + "disposition_rule"),
                CutoverMode = reader.ReadString(line, "cutover_mode", prefix + "cutover_mode"),
                EffectiveDate = reader.ReadDateOnly(line, "effective_date", prefix + "effective_date"),
                LotSerialCutover = reader.ReadString(line, "lot_serial_cutover", prefix + "lot_serial_cutover"),
            }),
            AffectedBoms = Lines(reader.ReadArray(body, "affected_boms"), "affected_boms", (line, prefix) => new AffectedBomInput
            {
                BomId = reader.ReadGuid(line, "bom_id", prefix + "bom_id"),
                Note = reader.ReadString(line, "note", prefix + "note"),
            }),
        };

    private static Optional<IReadOnlyList<T>?> Lines<T>(Optional<IReadOnlyList<JsonElement>?> entries, string name, Func<JsonElement, string, T> read)
    {
        if (!entries.HasValue)
        {
            return default;
        }

        IReadOnlyList<T>? lines = entries.Value is null
            ? null
            : [.. entries.Value.Select((line, index) => read(line, string.Create(CultureInfo.InvariantCulture, $"{name}.{index}.")))];
        return new Optional<IReadOnlyList<T>?>(lines);
    }
}
