// <copyright file="ListAccessLogsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Siem;
using FluentValidation;

namespace FatturaFacile.Application.Siem;

/// <summary>Validates <see cref="ListAccessLogsQuery"/>.</summary>
public sealed class ListAccessLogsQueryValidator : AbstractValidator<ListAccessLogsQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListAccessLogsQueryValidator"/> class.</summary>
    public ListAccessLogsQueryValidator()
    {
        this.RangeRules(r => r.From, r => r.To);
        this.PagingRules(r => r.Paging);
        _ = RuleFor(r => r.EventType).OneOf(AccessEventTypes.All).OverridePropertyName("event_type");
        _ = RuleFor(r => r.UserId).Identifier().OverridePropertyName("user_id");
        _ = RuleFor(r => r.IpAddress).IpAddress().OverridePropertyName("ip_address");
        _ = RuleFor(r => r.CountryCode).Length(2).When(r => !string.IsNullOrEmpty(r.CountryCode)).OverridePropertyName("country_code");
        _ = RuleFor(r => r.ClientPlatform).OneOf(ClientPlatforms.All).OverridePropertyName("client_platform");
        _ = RuleFor(r => r.SysadminOnly).Flag().OverridePropertyName("sysadmin_only");
        _ = RuleFor(r => r.Anomaly).OneOf(AccessAnomalies.All).OverridePropertyName("anomaly");
        _ = RuleFor(r => r.AnomaliesOnly).Flag().OverridePropertyName("anomalies_only");
    }
}
