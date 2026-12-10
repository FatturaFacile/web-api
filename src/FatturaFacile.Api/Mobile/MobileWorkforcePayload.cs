// <copyright file="MobileWorkforcePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Mobile.Workforce;
using FluentValidation;

namespace FatturaFacile.Api.Mobile;

/// <summary>
/// Reads the parameters and the bodies of the work site and shift routes of the mobile app, reporting values of the wrong type with
/// the validation errors.
/// </summary>
public static class MobileWorkforcePayload
{
    /// <summary>Reads the window of the shifts to list.</summary>
    /// <param name="query">The query string.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The query.</returns>
    public static Task<ListShiftsQuery> ListShiftsAsync(IQueryCollection query, IValidator<ListShiftsQuery> validator, CancellationToken cancellationToken)
    {
        var body = MobileQueryBody.Read(query, "from", "to", "user_id");
        var reader = new JsonFieldReader();
        var command = new ListShiftsQuery(
            reader.ReadDate(body, "from").Value,
            reader.ReadDate(body, "to").Value,
            reader.ReadGuid(body, "user_id").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a work site to create.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateWorkSiteCommand> CreateWorkSiteAsync(JsonElement body, IValidator<CreateWorkSiteCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateWorkSiteCommand(
            reader.ReadString(body, "name").Value,
            reader.ReadDecimal(body, "latitude").Value,
            reader.ReadDecimal(body, "longitude").Value,
            reader.ReadInt(body, "radius_meters").Value,
            reader.ReadBoolean(body, "is_active").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the fields of a work site to change; the fields that are absent stay as they are.</summary>
    /// <param name="id">The work site.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateWorkSiteCommand> UpdateWorkSiteAsync(Guid id, JsonElement body, IValidator<UpdateWorkSiteCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateWorkSiteCommand(
            id,
            reader.ReadString(body, "name"),
            reader.ReadDecimal(body, "latitude"),
            reader.ReadDecimal(body, "longitude"),
            reader.ReadInt(body, "radius_meters"),
            reader.ReadBoolean(body, "is_active"));
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a shift to plan.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateShiftCommand> CreateShiftAsync(JsonElement body, IValidator<CreateShiftCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateShiftCommand(
            reader.ReadGuid(body, "user_id").Value,
            reader.ReadGuid(body, "work_site_id").Value,
            reader.ReadDate(body, "starts_at").Value,
            reader.ReadDate(body, "ends_at").Value,
            reader.ReadString(body, "shift_type").Value,
            reader.ReadString(body, "notes").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }
}
