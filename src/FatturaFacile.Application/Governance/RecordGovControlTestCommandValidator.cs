// <copyright file="RecordGovControlTestCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Governance;
using FluentValidation;

namespace FatturaFacile.Application.Governance;

/// <summary>Checks <see cref="RecordGovControlTestCommand"/>.</summary>
public sealed class RecordGovControlTestCommandValidator : AbstractValidator<RecordGovControlTestCommand>
{
    /// <summary>Initializes a new instance of the <see cref="RecordGovControlTestCommandValidator"/> class.</summary>
    /// <param name="clock">The clock.</param>
    public RecordGovControlTestCommandValidator(GovernanceClock clock)
    {
        ArgumentNullException.ThrowIfNull(clock);
        _ = RuleFor(c => c.Input.TestedOn).NotNull().Must(d => d is null || d <= clock.Today)
            .WithMessage("The test cannot be in the future.").OverridePropertyName("tested_on");
        _ = RuleFor(c => c.Input.Result).Must(v => v is not null && GovTestResults.All.Contains(v, StringComparer.Ordinal))
            .WithMessage("Send pass, partial or fail.").OverridePropertyName("result");
        _ = RuleFor(c => c.Input.SampleSize).InclusiveBetween(1, 1_000_000).OverridePropertyName("sample_size");
        _ = RuleFor(c => c.Input.ExceptionsFound).InclusiveBetween(0, 1_000_000).OverridePropertyName("exceptions_found");
        _ = RuleFor(c => c.Input.ExceptionsFound).Must((c, v) => v is null || v <= c.Input.SampleSize)
            .WithMessage("The exceptions cannot exceed the sample size.").OverridePropertyName("exceptions_found");
        _ = RuleFor(c => c.Input.Notes).MaximumLength(GovRisk.TextMaxLength).OverridePropertyName("notes");
        _ = RuleFor(c => c.Input.EvidenceDocumentIds)
            .Must(ids => ids is null || ids.Count <= 20).WithMessage("At most 20 evidence documents.")
            .Must(ids => ids is null || ids.ToHashSet().Count == ids.Count).WithMessage("The evidence documents must be distinct.")
            .OverridePropertyName("evidence_document_ids");
    }
}
