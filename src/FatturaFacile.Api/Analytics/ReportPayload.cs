// <copyright file="ReportPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Analytics.Designer;
using FluentValidation;

namespace FatturaFacile.Api.Analytics;

/// <summary>Reads the bodies of the report designer. The definition may be at the top level of the body.</summary>
public static class ReportPayload
{
    /// <summary>The definition of a report.</summary>
    /// <param name="reader">The reader.</param>
    /// <param name="body">The body.</param>
    /// <returns>The definition.</returns>
    public static ReportDocument Document(JsonFieldReader reader, JsonElement body)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return new ReportDocument(
            reader.ReadString(body, "dataset").Value,
            reader.ReadStructure(body, "spec").Value,
            reader.ReadStructure(body, "pivot").Value,
            reader.ReadStructure(body, "calculated_fields").Value,
            reader.ReadStructure(body, "conditional_formatting").Value,
            reader.ReadStructure(body, "chart_config").Value);
    }

    /// <summary>The command that saves a report.</summary>
    /// <param name="body">The body.</param>
    /// <param name="id">The report to replace, if any.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SaveDesignedReportCommand> SaveAsync(
        JsonElement body,
        Guid? id,
        IValidator<SaveDesignedReportCommand> validator,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SaveDesignedReportCommand(
            id,
            reader.ReadString(body, "name").Value,
            reader.ReadString(body, "description").Value,
            Document(reader, body),
            reader.ReadString(body, "visibility").Value,
            reader.ReadStringList(body, "shared_role_ids").Value,
            reader.ReadStringList(body, "shared_with").Value,
            reader.ReadBoolean(body, "is_shared").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }
}
