// <copyright file="ListTechnicalErrorsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Siem;
using FluentValidation;

namespace FatturaFacile.Application.Siem;

/// <summary>Validates <see cref="ListTechnicalErrorsQuery"/>.</summary>
public sealed class ListTechnicalErrorsQueryValidator : AbstractValidator<ListTechnicalErrorsQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListTechnicalErrorsQueryValidator"/> class.</summary>
    public ListTechnicalErrorsQueryValidator()
    {
        this.RangeRules(r => r.From, r => r.To);
        this.PagingRules(r => r.Paging);
        _ = RuleFor(r => r.TraceId).Matches("^[0-9a-fA-F]{32}$").When(r => !string.IsNullOrEmpty(r.TraceId)).OverridePropertyName("trace_id");
        _ = RuleFor(r => r.ServiceComponent).OneOf(ServiceComponents.All).OverridePropertyName("service_component");
        _ = RuleFor(r => r.Severity).OneOf(ErrorSeverities.All).OverridePropertyName("severity");
        _ = RuleFor(r => r.Bucket).OneOf(["hour", "day"]).OverridePropertyName("bucket");
    }
}
