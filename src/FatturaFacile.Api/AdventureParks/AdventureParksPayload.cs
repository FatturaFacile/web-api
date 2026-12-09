// <copyright file="AdventureParksPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.AdventureParks.DailyChecks;
using FatturaFacile.Application.AdventureParks.Ppe;
using FatturaFacile.Application.AdventureParks.Workshops;
using FatturaFacile.Application.Messaging;
using FluentValidation;

namespace FatturaFacile.Api.AdventureParks;

/// <summary>
/// Reads the JSON bodies of the adventure parks, reporting values of the wrong type with the validation errors.
/// </summary>
public static class AdventureParksPayload
{
    /// <summary>Reads a new item.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreatePpeCommand> CreatePpeAsync(JsonElement body, IValidator<CreatePpeCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = WithRegisterFields(reader, body, WithSharedFields(reader, body, new CreatePpeCommand { SerialCode = reader.ReadString(body, "serial_code") }));
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the change of an item.</summary>
    /// <param name="id">The item.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdatePpeCommand> UpdatePpeAsync(Guid id, JsonElement body, IValidator<UpdatePpeCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = WithRegisterFields(reader, body, WithSharedFields(reader, body, new UpdatePpeCommand { Id = id, SerialCode = reader.ReadString(body, "serial_code") }));
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a batch of items; the register history fields are not accepted.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreatePpeBatchCommand> CreatePpeBatchAsync(JsonElement body, IValidator<CreatePpeBatchCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = WithSharedFields(reader, body, new CreatePpeBatchCommand { Prefix = reader.ReadString(body, "prefix"), Count = reader.ReadInt(body, "count") });
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads an inspection.</summary>
    /// <param name="ppeId">The item.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RecordPpeInspectionCommand> InspectionAsync(Guid ppeId, JsonElement body, IValidator<RecordPpeInspectionCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RecordPpeInspectionCommand
        {
            PpeId = ppeId,
            InspectionType = reader.ReadString(body, "inspection_type").Value,
            Outcome = reader.ReadString(body, "outcome").Value,
            InspectedOn = reader.ReadDateOnly(body, "inspected_on").Value,
            InspectorName = reader.ReadString(body, "inspector_name").Value,
            InspectorLicenseNumber = reader.ReadString(body, "inspector_license_number").Value,
            Signature = reader.ReadString(body, "signature").Value,
            Notes = reader.ReadString(body, "notes").Value,
            Checklist = reader.ReadArray(body, "checklist").Value?.Select((item, index) => new ChecklistItemInput(
                reader.ReadString(item, "key", Path("checklist", index, "key")).Value,
                reader.ReadBoolean(item, "ok", Path("checklist", index, "ok")).Value)).ToList(),
            NextDueDate = reader.ReadDateOnly(body, "next_due_date").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a daily opening check.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RecordDailyCheckCommand> DailyCheckAsync(JsonElement body, IValidator<RecordDailyCheckCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RecordDailyCheckCommand
        {
            CheckDate = reader.ReadDateOnly(body, "check_date").Value,
            CheckedByName = reader.ReadString(body, "checked_by_name").Value,
            Items = reader.ReadArray(body, "items").Value?.Select((item, index) => new DailyCheckItemInput(
                reader.ReadString(item, "key", Path("items", index, "key")).Value,
                reader.ReadBoolean(item, "ok", Path("items", index, "ok")).Value,
                reader.ReadString(item, "notes", Path("items", index, "notes")).Value)).ToList(),
            Signature = reader.ReadString(body, "signature").Value,
            Notes = reader.ReadString(body, "notes").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a new workshop.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateWorkshopCommand> CreateWorkshopAsync(JsonElement body, IValidator<CreateWorkshopCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = WithWorkshopFields(reader, body, new CreateWorkshopCommand());
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the change of a workshop.</summary>
    /// <param name="id">The workshop.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateWorkshopCommand> UpdateWorkshopAsync(Guid id, JsonElement body, IValidator<UpdateWorkshopCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = WithWorkshopFields(reader, body, new UpdateWorkshopCommand { Id = id });
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static string Path(string list, int index, string field) => $"{list}.{index.ToString(CultureInfo.InvariantCulture)}.{field}";

    private static T WithSharedFields<T>(JsonFieldReader reader, JsonElement body, T command)
        where T : PpeFields =>
        (T)((PpeFields)command with
        {
            Category = reader.ReadString(body, "category"),
            Size = reader.ReadString(body, "size"),
            MinHeightCm = reader.ReadInt(body, "min_height_cm"),
            MaxHeightCm = reader.ReadInt(body, "max_height_cm"),
            MinWeightKg = reader.ReadInt(body, "min_weight_kg"),
            MaxWeightKg = reader.ReadInt(body, "max_weight_kg"),
            Brand = reader.ReadString(body, "brand"),
            Model = reader.ReadString(body, "model"),
            BatchNumber = reader.ReadString(body, "batch_number"),
            PurchaseDate = reader.ReadDateOnly(body, "purchase_date"),
            FirstUseDate = reader.ReadDateOnly(body, "first_use_date"),
            ManufacturerMaxLifespanDate = reader.ReadDateOnly(body, "manufacturer_max_lifespan_date"),
            NextInspectionDueDate = reader.ReadDateOnly(body, "next_inspection_due_date"),
        });

    private static T WithRegisterFields<T>(JsonFieldReader reader, JsonElement body, T command)
        where T : PpeFields =>
        (T)((PpeFields)command with
        {
            RentalCycleCount = reader.ReadInt(body, "rental_cycle_count"),
            CumulativeUsageHours = reader.ReadDecimal(body, "cumulative_usage_hours"),
            LastInspectionDate = reader.ReadDateOnly(body, "last_inspection_date"),
            Status = reader.ReadString(body, "status"),
            Notes = reader.ReadString(body, "notes"),
        });

    private static T WithWorkshopFields<T>(JsonFieldReader reader, JsonElement body, T command)
        where T : WorkshopFields =>
        (T)((WorkshopFields)command with
        {
            Code = reader.ReadString(body, "code"),
            DurationMinutes = reader.ReadInt(body, "duration_minutes"),
            MaxParticipants = reader.ReadInt(body, "max_participants"),
            PricePerStudent = reader.ReadDecimal(body, "price_per_student"),
            NameTranslations = Translations(reader, body, "name_translations"),
            DescriptionTranslations = Translations(reader, body, "description_translations"),
            IsActive = reader.ReadBoolean(body, "is_active"),
        });

    private static Optional<IReadOnlyDictionary<string, string?>?> Translations(JsonFieldReader reader, JsonElement body, string name)
    {
        // Laravel renders an empty map as "[]", which clients send back.
        var emptyList = body.ValueKind == JsonValueKind.Object
            && body.TryGetProperty(name, out var value)
            && value.ValueKind == JsonValueKind.Array
            && value.GetArrayLength() == 0;
        return emptyList
            ? new Optional<IReadOnlyDictionary<string, string?>?>(new Dictionary<string, string?>(StringComparer.Ordinal))
            : reader.ReadStringMap(body, name);
    }
}
