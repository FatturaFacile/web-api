// <copyright file="KpiAlertPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.KpiDashboards;
using FluentValidation;

namespace FatturaFacile.Api.KpiDashboards;

/// <summary>Reads the body of a threshold rule.</summary>
public static class KpiAlertPayload
{
    /// <summary>Builds the command.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ConfigureKpiAlertCommand> ReadAsync(JsonElement body, IValidator<ConfigureKpiAlertCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ConfigureKpiAlertCommand
        {
            RuleId = reader.ReadGuid(body, "rule_id"),
            KpiCode = reader.ReadString(body, "kpi_code"),
            Operator = reader.ReadString(body, "operator"),
            WarningValue = reader.ReadDecimal(body, "warning_value"),
            CriticalValue = reader.ReadDecimal(body, "critical_value"),
            Channels = reader.ReadStringList(body, "channels"),
            CooldownMinutes = reader.ReadInt(body, "cooldown_minutes"),
            IsActive = reader.ReadBoolean(body, "is_active"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }
}
