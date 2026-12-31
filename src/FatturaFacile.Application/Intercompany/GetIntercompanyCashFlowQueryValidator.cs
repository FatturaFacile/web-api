// <copyright file="GetIntercompanyCashFlowQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Intercompany;
using FluentValidation;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Validates <see cref="GetIntercompanyCashFlowQuery"/>.
/// </summary>
public sealed class GetIntercompanyCashFlowQueryValidator : AbstractValidator<GetIntercompanyCashFlowQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GetIntercompanyCashFlowQueryValidator"/> class.
    /// </summary>
    public GetIntercompanyCashFlowQueryValidator()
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
