// <copyright file="TransmitSwissdecDeclarationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Checks <see cref="TransmitSwissdecDeclarationCommand"/>.</summary>
public sealed class TransmitSwissdecDeclarationCommandValidator : AbstractValidator<TransmitSwissdecDeclarationCommand>
{
    /// <summary>Initializes a new instance of the <see cref="TransmitSwissdecDeclarationCommandValidator"/> class.</summary>
    public TransmitSwissdecDeclarationCommandValidator()
    {
        _ = RuleFor(c => c).Custom((request, context) => SwissdecRules.Check(request.Year, request.Version, context));
    }
}
