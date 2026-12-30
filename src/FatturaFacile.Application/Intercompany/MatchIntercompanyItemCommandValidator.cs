// <copyright file="MatchIntercompanyItemCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Validates <see cref="MatchIntercompanyItemCommand"/>.
/// </summary>
public sealed class MatchIntercompanyItemCommandValidator : AbstractValidator<MatchIntercompanyItemCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="MatchIntercompanyItemCommandValidator"/> class.
    /// </summary>
    public MatchIntercompanyItemCommandValidator()
    {
        _ = RuleFor(c => c.CounterpartDocumentId)
            .NotNull().WithMessage("The counterpart document id field is required.")
            .OverridePropertyName("counterpart_document_id");
    }
}
