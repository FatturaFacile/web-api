// <copyright file="AdventureParksTicketPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.AdventureParks.Slots;
using FatturaFacile.Application.AdventureParks.Tickets;
using FluentValidation;

namespace FatturaFacile.Api.AdventureParks;

/// <summary>
/// Reads the JSON bodies of the slots and of the dressing desk, reporting values of the wrong type with the validation errors.
/// </summary>
public static class AdventureParksTicketPayload
{
    /// <summary>Reads a new slot.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateSlotCommand> CreateSlotAsync(JsonElement body, IValidator<CreateSlotCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = WithSlotFields(reader, body, new CreateSlotCommand());
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the change of a slot.</summary>
    /// <param name="id">The slot.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateSlotCommand> UpdateSlotAsync(Guid id, JsonElement body, IValidator<UpdateSlotCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = WithSlotFields(reader, body, new UpdateSlotCommand { Id = id });
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a booking.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<BookTicketCommand> BookTicketAsync(JsonElement body, IValidator<BookTicketCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new BookTicketCommand
        {
            SlotId = reader.ReadGuid(body, "slot_id").Value,
            SlotDate = reader.ReadDateOnly(body, "slot_date").Value,
            ContactName = reader.ReadString(body, "contact_name").Value,
            ContactEmail = reader.ReadString(body, "contact_email").Value,
            ContactPhone = reader.ReadString(body, "contact_phone").Value,
            PaymentStatus = reader.ReadString(body, "payment_status").Value,
            Lines = reader.ReadArray(body, "lines").Value?.Select((item, index) => new TicketLineInput(
                reader.ReadString(item, "size", Path("lines", index, "size")).Value,
                reader.ReadInt(item, "quantity", Path("lines", index, "quantity")).Value)).ToList(),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the handing out of an item.</summary>
    /// <param name="ticketId">The ticket.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<AssignPpeCommand> AssignPpeAsync(Guid ticketId, JsonElement body, IValidator<AssignPpeCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new AssignPpeCommand
        {
            TicketId = ticketId,
            ParticipantId = reader.ReadGuid(body, "participant_id").Value,
            Barcode = reader.ReadString(body, "barcode").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the return of the equipment.</summary>
    /// <param name="ticketId">The ticket.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ReturnPpeCommand> ReturnPpeAsync(Guid ticketId, JsonElement body, IValidator<ReturnPpeCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ReturnPpeCommand
        {
            TicketId = ticketId,
            Barcodes = reader.ReadStringList(body, "barcodes").Value,
            UsageHours = reader.ReadDecimal(body, "usage_hours").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a safety briefing.</summary>
    /// <param name="ticketId">The ticket.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RecordBriefingCommand> BriefingAsync(Guid ticketId, JsonElement body, IValidator<RecordBriefingCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RecordBriefingCommand { TicketId = ticketId, InstructorId = reader.ReadGuid(body, "instructor_id").Value };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static string Path(string list, int index, string field) => $"{list}.{index.ToString(CultureInfo.InvariantCulture)}.{field}";

    private static T WithSlotFields<T>(JsonFieldReader reader, JsonElement body, T command)
        where T : SlotFields =>
        (T)((SlotFields)command with
        {
            StartTime = reader.ReadString(body, "start_time"),
            EndTime = reader.ReadString(body, "end_time"),
            WristbandColor = reader.ReadString(body, "wristband_color"),
            Weekdays = reader.ReadDecimalList(body, "weekdays"),
            IsActive = reader.ReadBoolean(body, "is_active"),
        });
}
