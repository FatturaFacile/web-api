// <copyright file="EnrolmentFormRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Associations;

namespace FatturaFacile.Application.Associations.Enrolment;

/// <summary>Reads the configuration of an enrolment form.</summary>
public static class EnrolmentFormRules
{
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web);

    /// <summary>Tells whether a form accepts applications.</summary>
    /// <param name="form">The form.</param>
    /// <param name="now">The moment, in UTC.</param>
    /// <returns><see langword="true"/> when open.</returns>
    public static bool IsOpen(AssociationEnrolmentForm form, DateTime now)
    {
        ArgumentNullException.ThrowIfNull(form);
        var started = form.OpensAt is null || form.OpensAt < now;
        var ended = form.ClosesAt is not null && form.ClosesAt <= now;
        return form.IsActive && started && !ended;
    }

    /// <summary>Reads the extra fields of a form.</summary>
    /// <param name="form">The form.</param>
    /// <returns>The fields.</returns>
    public static IReadOnlyList<EnrolmentFieldDefinition> Fields(AssociationEnrolmentForm form)
    {
        ArgumentNullException.ThrowIfNull(form);
        return string.IsNullOrWhiteSpace(form.FieldsJson)
            ? []
            : JsonSerializer.Deserialize<List<EnrolmentFieldDefinition>>(form.FieldsJson, Options) ?? [];
    }
}
