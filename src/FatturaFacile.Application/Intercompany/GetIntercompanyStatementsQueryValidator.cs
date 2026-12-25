// <copyright file="GetIntercompanyStatementsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Intercompany;
using FluentValidation;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Validates <see cref="GetIntercompanyStatementsQuery"/>.
/// </summary>
public sealed class GetIntercompanyStatementsQueryValidator : AbstractValidator<GetIntercompanyStatementsQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GetIntercompanyStatementsQueryValidator"/> class.
    /// </summary>
    public GetIntercompanyStatementsQueryValidator()
    {
        _ = RuleFor(q => q.Standard)
            .Must(v => IntercompanyVocabulary.Standards.Contains(v, StringComparer.Ordinal))
            .When(q => q.Standard is not null)
            .OverridePropertyName("standard");
        _ = RuleFor(q => q.Statement)
            .Must(v => IntercompanyStatementSelection.Values.Contains(v, StringComparer.Ordinal))
            .When(q => q.Statement is not null)
            .OverridePropertyName("statement");
    }
}
