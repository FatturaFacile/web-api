// <copyright file="MergeCrmLeadsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Crm.Leads;

/// <summary>Validates <see cref="MergeCrmLeadsCommand"/>.</summary>
public sealed class MergeCrmLeadsCommandValidator : AbstractValidator<MergeCrmLeadsCommand>
{
    /// <summary>Initializes a new instance of the <see cref="MergeCrmLeadsCommandValidator"/> class.</summary>
    public MergeCrmLeadsCommandValidator()
    {
        _ = RuleFor(c => c.DuplicateId).NotEmpty().OverridePropertyName("duplicate_id");
    }
}
