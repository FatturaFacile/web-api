// <copyright file="ListOptOutsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AiGovernance.AuditLogs;
using FatturaFacile.Domain.AiGovernance;
using FluentValidation;

namespace FatturaFacile.Application.AiGovernance.OptOuts;

/// <summary>
/// Validates the filters of <see cref="ListOptOutsQuery"/>: a filter the registry cannot read is reported instead of ignored.
/// </summary>
public sealed class ListOptOutsQueryValidator : AbstractValidator<ListOptOutsQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListOptOutsQueryValidator"/> class.</summary>
    public ListOptOutsQueryValidator()
    {
        _ = RuleFor(q => q.Filter.SubjectType)
            .Must(value => OptOutSubjectTypes.All.Contains(value, StringComparer.Ordinal))
            .WithMessage("The selected subject type is invalid.")
            .When(q => !string.IsNullOrWhiteSpace(q.Filter.SubjectType))
            .OverridePropertyName("subject_type");
        _ = RuleFor(q => q.Filter.SubjectId)
            .Must(value => Guid.TryParse(value, out _))
            .WithMessage("The subject id field must be a valid UUID.")
            .When(q => !string.IsNullOrWhiteSpace(q.Filter.SubjectId))
            .OverridePropertyName("subject_id");
        _ = RuleFor(q => q.Filter.Active)
            .Must(value => AuditLogFilter.TryParseFlag(value, out _))
            .WithMessage("The active field must be true or false.")
            .When(q => !string.IsNullOrWhiteSpace(q.Filter.Active))
            .OverridePropertyName("active");
    }
}
