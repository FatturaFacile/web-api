// <copyright file="MergeCrmDuplicateCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Crm.Common;
using FluentValidation;

namespace FatturaFacile.Application.Crm.Leads;

/// <summary>Validates <see cref="MergeCrmDuplicateCommand"/>.</summary>
public sealed class MergeCrmDuplicateCommandValidator : AbstractValidator<MergeCrmDuplicateCommand>
{
    /// <summary>Initializes a new instance of the <see cref="MergeCrmDuplicateCommandValidator"/> class.</summary>
    public MergeCrmDuplicateCommandValidator()
    {
        _ = RuleFor(c => c.Survivor).Must(v => v is not null && CrmChoices.Allows(v, "lead", "candidate")).OverridePropertyName("survivor").WithMessage("The survivor must be lead or candidate.");
        _ = RuleFor(c => c.FieldChoices)
            .Must(v => v?.All(p => CrmLeadMerger.MergeableFields.Contains(p.Key, StringComparer.Ordinal) && CrmChoices.Allows(p.Value, "lead", "candidate")) != false)
            .OverridePropertyName("field_choices")
            .WithMessage("The field choices are not valid.");
    }
}
