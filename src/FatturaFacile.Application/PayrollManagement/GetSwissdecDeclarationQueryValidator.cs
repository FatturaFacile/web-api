// <copyright file="GetSwissdecDeclarationQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Checks <see cref="GetSwissdecDeclarationQuery"/>.</summary>
public sealed class GetSwissdecDeclarationQueryValidator : AbstractValidator<GetSwissdecDeclarationQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetSwissdecDeclarationQueryValidator"/> class.</summary>
    public GetSwissdecDeclarationQueryValidator()
    {
        _ = RuleFor(c => c).Custom((request, context) => SwissdecRules.Check(request.Year, request.Version, context));
    }
}
