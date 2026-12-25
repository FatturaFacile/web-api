// <copyright file="ReportDefinitionPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Analytics;
using FluentValidation;

namespace FatturaFacile.Api.Analytics;

/// <summary>Reads the body of a saved report.</summary>
public static class ReportDefinitionPayload
{
    /// <summary>Builds the command.</summary>
    /// <param name="body">The body.</param>
    /// <param name="id">The report to replace, if any.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SaveReportDefinitionCommand> ReadAsync(
        JsonElement body,
        Guid? id,
        IValidator<SaveReportDefinitionCommand> validator,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SaveReportDefinitionCommand(
            id,
            reader.ReadString(body, "name").Value,
            reader.ReadString(body, "description").Value,
            reader.ReadStringList(body, "kpis").Value,
            reader.ReadString(body, "period_preset").Value,
            reader.ReadString(body, "from_date").Value,
            reader.ReadString(body, "to_date").Value,
            reader.ReadString(body, "compare").Value,
            reader.ReadBoolean(body, "is_shared").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }
}
