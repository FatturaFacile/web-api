// <copyright file="ShopFloorPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.ShopFloor.JobCards;
using FatturaFacile.Application.ShopFloor.Mes;
using FluentValidation;

namespace FatturaFacile.Api.ShopFloor;

/// <summary>Reads the bodies of the MES board and job card requests.</summary>
public static class ShopFloorPayload
{
    /// <summary>Reads a take-over.</summary>
    /// <param name="body">The body.</param>
    /// <param name="headerKey">The Idempotency-Key header.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<TakeOverPhaseCommand> TakeOverAsync(JsonElement body, string? headerKey, IValidator<TakeOverPhaseCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new TakeOverPhaseCommand
        {
            IdempotencyKey = Key(reader, body, headerKey),
            ExpectedVersion = reader.ReadInt(body, "expected_version"),
            OccurredAt = reader.ReadDate(body, "occurred_at"),
            ProductionOrderOperationId = reader.ReadGuid(body, "production_order_operation_id"),
            OperatorId = reader.ReadGuid(body, "operator_id"),
            MachineId = reader.ReadGuid(body, "machine_id"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a setup start.</summary>
    /// <param name="id">The phase.</param>
    /// <param name="body">The body.</param>
    /// <param name="headerKey">The Idempotency-Key header.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<StartSetupCommand> StartSetupAsync(Guid id, JsonElement body, string? headerKey, IValidator<StartSetupCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new StartSetupCommand
        {
            Id = id,
            IdempotencyKey = Key(reader, body, headerKey),
            ExpectedVersion = reader.ReadInt(body, "expected_version"),
            OccurredAt = reader.ReadDate(body, "occurred_at"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a production start.</summary>
    /// <param name="id">The phase.</param>
    /// <param name="body">The body.</param>
    /// <param name="headerKey">The Idempotency-Key header.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<StartProductionCommand> StartProductionAsync(Guid id, JsonElement body, string? headerKey, IValidator<StartProductionCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new StartProductionCommand
        {
            Id = id,
            IdempotencyKey = Key(reader, body, headerKey),
            ExpectedVersion = reader.ReadInt(body, "expected_version"),
            OccurredAt = reader.ReadDate(body, "occurred_at"),
            MachineMode = reader.ReadString(body, "machine_mode"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a suspension.</summary>
    /// <param name="id">The phase.</param>
    /// <param name="body">The body.</param>
    /// <param name="headerKey">The Idempotency-Key header.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SuspendPhaseCommand> SuspendAsync(Guid id, JsonElement body, string? headerKey, IValidator<SuspendPhaseCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SuspendPhaseCommand
        {
            Id = id,
            IdempotencyKey = Key(reader, body, headerKey),
            ExpectedVersion = reader.ReadInt(body, "expected_version"),
            OccurredAt = reader.ReadDate(body, "occurred_at"),
            Reason = reader.ReadString(body, "reason"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a resume.</summary>
    /// <param name="id">The phase.</param>
    /// <param name="body">The body.</param>
    /// <param name="headerKey">The Idempotency-Key header.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ResumePhaseCommand> ResumeAsync(Guid id, JsonElement body, string? headerKey, IValidator<ResumePhaseCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ResumePhaseCommand
        {
            Id = id,
            IdempotencyKey = Key(reader, body, headerKey),
            ExpectedVersion = reader.ReadInt(body, "expected_version"),
            OccurredAt = reader.ReadDate(body, "occurred_at"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a declaration.</summary>
    /// <param name="id">The phase.</param>
    /// <param name="body">The body.</param>
    /// <param name="headerKey">The Idempotency-Key header.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<DeclareProductionCommand> DeclareAsync(Guid id, JsonElement body, string? headerKey, IValidator<DeclareProductionCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new DeclareProductionCommand
        {
            Id = id,
            IdempotencyKey = Key(reader, body, headerKey),
            ExpectedVersion = reader.ReadInt(body, "expected_version"),
            OccurredAt = reader.ReadDate(body, "occurred_at"),
            GoodQuantity = reader.ReadDecimal(body, "good_quantity"),
            ScrapQuantity = reader.ReadDecimal(body, "scrap_quantity"),
            DefectReason = reader.ReadString(body, "defect_reason"),
            Note = reader.ReadString(body, "note"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a material consumption.</summary>
    /// <param name="id">The phase.</param>
    /// <param name="body">The body.</param>
    /// <param name="headerKey">The Idempotency-Key header.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ConsumeMaterialCommand> ConsumeAsync(Guid id, JsonElement body, string? headerKey, IValidator<ConsumeMaterialCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ConsumeMaterialCommand
        {
            Id = id,
            IdempotencyKey = Key(reader, body, headerKey),
            ExpectedVersion = reader.ReadInt(body, "expected_version"),
            OccurredAt = reader.ReadDate(body, "occurred_at"),
            MfgItemId = reader.ReadGuid(body, "mfg_item_id"),
            LotCode = reader.ReadString(body, "lot_code"),
            Quantity = reader.ReadDecimal(body, "quantity"),
            OverConsumptionConfirmed = reader.ReadBoolean(body, "over_consumption_confirmed"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a phase closing.</summary>
    /// <param name="id">The phase.</param>
    /// <param name="body">The body.</param>
    /// <param name="headerKey">The Idempotency-Key header.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ClosePhaseCommand> CloseAsync(Guid id, JsonElement body, string? headerKey, IValidator<ClosePhaseCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ClosePhaseCommand
        {
            Id = id,
            IdempotencyKey = Key(reader, body, headerKey),
            ExpectedVersion = reader.ReadInt(body, "expected_version"),
            OccurredAt = reader.ReadDate(body, "occurred_at"),
            PostingDate = reader.ReadDateOnly(body, "posting_date"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a job card start.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<StartJobCardCommand> StartJobCardAsync(JsonElement body, IValidator<StartJobCardCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new StartJobCardCommand
        {
            ProductionOrderOperationId = reader.ReadGuid(body, "production_order_operation_id"),
            OperatorId = reader.ReadGuid(body, "operator_id"),
            MachineId = reader.ReadGuid(body, "machine_id"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a job card completion.</summary>
    /// <param name="id">The job card.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CompleteJobCardCommand> CompleteJobCardAsync(Guid id, JsonElement body, IValidator<CompleteJobCardCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CompleteJobCardCommand
        {
            Id = id,
            GoodUnits = reader.ReadDecimal(body, "good_units"),
            ScrapUnits = reader.ReadDecimal(body, "scrap_units"),
            ScrapReason = reader.ReadString(body, "scrap_reason"),
            SetupMinutes = reader.ReadDecimal(body, "setup_minutes"),
            LaborMinutes = reader.ReadDecimal(body, "labor_minutes"),
            IsFinal = reader.ReadBoolean(body, "is_final"),
            PostingDate = reader.ReadDateOnly(body, "posting_date"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a downtime report.</summary>
    /// <param name="id">The job card.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RecordDowntimeCommand> DowntimeAsync(Guid id, JsonElement body, IValidator<RecordDowntimeCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RecordDowntimeCommand
        {
            Id = id,
            DowntimeMinutes = reader.ReadDecimal(body, "downtime_minutes"),
            Reason = reader.ReadString(body, "reason"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the key from the body; a client that only sends the header is accepted too.</summary>
    /// <param name="reader">The field reader.</param>
    /// <param name="body">The body.</param>
    /// <param name="headerKey">The header.</param>
    /// <returns>The key.</returns>
    private static Optional<string?> Key(JsonFieldReader reader, JsonElement body, string? headerKey)
    {
        var sent = reader.ReadString(body, "idempotency_key");
        return string.IsNullOrEmpty(sent.Value) && !string.IsNullOrEmpty(headerKey) ? new Optional<string?>(headerKey) : sent;
    }
}
