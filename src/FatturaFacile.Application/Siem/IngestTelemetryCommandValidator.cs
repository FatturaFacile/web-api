// <copyright file="IngestTelemetryCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Siem;
using FluentValidation;

namespace FatturaFacile.Application.Siem;

/// <summary>Validates <see cref="IngestTelemetryCommand"/>.</summary>
public sealed class IngestTelemetryCommandValidator : AbstractValidator<IngestTelemetryCommand>
{
    /// <summary>Initializes a new instance of the <see cref="IngestTelemetryCommandValidator"/> class.</summary>
    public IngestTelemetryCommandValidator()
    {
        _ = RuleFor(c => c.Errors).NotEmpty().Must(e => e is null || e.Count <= 100).WithMessage("At most 100 errors are accepted.").OverridePropertyName("errors");
        _ = RuleForEach(c => c.Errors).NotNull().ChildRules(entry =>
        {
            _ = entry.RuleFor(e => e.TraceId).Length(32).OverridePropertyName("trace_id");
            _ = entry.RuleFor(e => e.SpanId).Length(16).OverridePropertyName("span_id");
            _ = entry.RuleFor(e => e.ServiceComponent).NotEmpty().Must(v => v is null || ServiceComponents.All.Contains(v, StringComparer.Ordinal)).OverridePropertyName("service_component");
            _ = entry.RuleFor(e => e.Severity).Must(v => v is null || ErrorSeverities.All.Contains(v, StringComparer.Ordinal)).OverridePropertyName("severity");
            _ = entry.RuleFor(e => e.ExceptionClass).MaximumLength(255).OverridePropertyName("exception_class");
            _ = entry.RuleFor(e => e.Message).NotEmpty().MaximumLength(4000).OverridePropertyName("message");
            _ = entry.RuleFor(e => e.StackTrace).MaximumLength(40_000).OverridePropertyName("stack_trace");
            _ = entry.RuleFor(e => e.RequestRoute).MaximumLength(255).OverridePropertyName("request_route");
            _ = entry.RuleFor(e => e.HttpStatusCode).InclusiveBetween(100, 599).OverridePropertyName("http_status_code");
            _ = entry.RuleFor(e => e.OccurredAt).Must(v => v is null || SiemDates.Parse(v, endOfDay: false) is not null).OverridePropertyName("occurred_at");
        }).OverridePropertyName("errors");
    }
}
