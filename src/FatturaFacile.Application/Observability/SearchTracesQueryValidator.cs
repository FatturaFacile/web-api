// <copyright file="SearchTracesQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;
using FatturaFacile.Application.Siem;
using FluentValidation;

namespace FatturaFacile.Application.Observability;

/// <summary>Validates <see cref="SearchTracesQuery"/>.</summary>
public sealed partial class SearchTracesQueryValidator : AbstractValidator<SearchTracesQuery>
{
    /// <summary>Initializes a new instance of the <see cref="SearchTracesQueryValidator"/> class.</summary>
    public SearchTracesQueryValidator()
    {
        _ = RuleFor(q => q.CorrelationId).MaximumLength(64).OverridePropertyName("correlation_id");
        _ = RuleFor(q => q.TraceId).Must(v => string.IsNullOrEmpty(v) || TracePattern.IsMatch(v))
            .WithMessage("The trace identifier must have 32 hexadecimal digits.").OverridePropertyName("trace_id");
        _ = RuleFor(q => q.TenantId).Must(v => string.IsNullOrEmpty(v) || Guid.TryParse(v, out _))
            .WithMessage("The company identifier is not valid.").OverridePropertyName("tenant_id");
        _ = RuleFor(q => q.Status).Must(v => string.IsNullOrEmpty(v) || StatusPattern.IsMatch(v))
            .WithMessage("The status must be a code or a class such as 5xx.").OverridePropertyName("status");
        _ = RuleFor(q => q.Route).MaximumLength(190).OverridePropertyName("route");
        _ = RuleFor(q => q.From).Must(v => string.IsNullOrEmpty(v) || SiemDates.Parse(v, endOfDay: false) is not null)
            .WithMessage("The start is not a valid date.").OverridePropertyName("from");
        _ = RuleFor(q => q.To).Must(v => string.IsNullOrEmpty(v) || SiemDates.Parse(v, endOfDay: true) is not null)
            .WithMessage("The end is not a valid date.").OverridePropertyName("to");
        _ = RuleFor(q => q).Must(q => !(SiemDates.Parse(q.From, endOfDay: false) > SiemDates.Parse(q.To, endOfDay: true)))
            .WithMessage("The end must not precede the start.").OverridePropertyName("to");
        _ = RuleFor(q => q.Limit).Must(v => NumberText.Within(v, 1, 200)).WithMessage("The limit must be a number from 1 to 200.").OverridePropertyName("limit");
    }

    [GeneratedRegex("^[0-9a-fA-F]{32}$", RegexOptions.None, matchTimeoutMilliseconds: 500)]
    private static partial Regex TracePattern { get; }

    [GeneratedRegex("^(?:[2-5]xx|[1-5][0-9]{2})$", RegexOptions.None, matchTimeoutMilliseconds: 500)]
    private static partial Regex StatusPattern { get; }
}
