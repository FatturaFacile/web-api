// <copyright file="SchoolBookingPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.AdventureParks.SchoolBookings;
using FluentValidation;

namespace FatturaFacile.Api.AdventureParks;

/// <summary>
/// Reads the requests of the school bookings, reporting values of the wrong type with the validation errors.
/// </summary>
public static class SchoolBookingPayload
{
    private const string WorkshopIdsKey = "workshop_ids";

    /// <summary>Reads a new booking.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateSchoolBookingCommand> CreateAsync(JsonElement body, IValidator<CreateSchoolBookingCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = (CreateSchoolBookingCommand)WithFields(reader, body, new CreateSchoolBookingCommand());
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the change of a booking.</summary>
    /// <param name="id">The booking.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateSchoolBookingCommand> UpdateAsync(Guid id, JsonElement body, IValidator<UpdateSchoolBookingCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = (UpdateSchoolBookingCommand)WithFields(reader, body, new UpdateSchoolBookingCommand { Id = id });
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>
    /// Reads the workshops of a quote: PHP style ("workshop_ids[]=a", "workshop_ids[0]=a") or repeated ("workshop_ids=a").
    /// </summary>
    /// <param name="query">The query string.</param>
    /// <returns>The identifiers as sent, or <see langword="null"/> when there are none.</returns>
    public static IReadOnlyList<string>? WorkshopIds(IQueryCollection query)
    {
        ArgumentNullException.ThrowIfNull(query);
        var ids = query
            .Where(pair => string.Equals(pair.Key, WorkshopIdsKey, StringComparison.Ordinal) || pair.Key.StartsWith(WorkshopIdsKey + "[", StringComparison.Ordinal))
            .SelectMany(pair => pair.Value.Select(value => value ?? string.Empty))
            .ToList();
        return ids.Count == 0 ? null : ids;
    }

    private static SchoolBookingFields WithFields(JsonFieldReader reader, JsonElement body, SchoolBookingFields command) =>
        command with
        {
            InstituteName = reader.ReadString(body, "institute_name"),
            MechanographicCode = reader.ReadString(body, "mechanographic_code"),
            IpaOfficeCode = reader.ReadString(body, "ipa_office_code"),
            CigCode = reader.ReadString(body, "cig_code"),
            CupCode = reader.ReadString(body, "cup_code"),
            SplitPayment = reader.ReadBoolean(body, "split_payment"),
            VisitDate = reader.ReadDateOnly(body, "visit_date"),
            StartTime = reader.ReadString(body, "start_time"),
            EndTime = reader.ReadString(body, "end_time"),
            WorkshopIds = reader.ReadStringList(body, WorkshopIdsKey),
            PicnicReserved = reader.ReadBoolean(body, "picnic_reserved"),
            PayingStudents = reader.ReadInt(body, "paying_students"),
            DisabledStudents = reader.ReadInt(body, "disabled_students"),
            AccompanyingTeachers = reader.ReadInt(body, "accompanying_teachers"),
            CustomerContactId = reader.ReadGuid(body, "customer_contact_id"),
        };
}
