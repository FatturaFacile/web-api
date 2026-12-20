// <copyright file="OpenMyPayslipCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ItalianPayroll;
using FluentValidation;

namespace FatturaFacile.Application.ItalianPayroll;

/// <summary>Checks <see cref="OpenMyPayslipCommand"/>.</summary>
public sealed class OpenMyPayslipCommandValidator : AbstractValidator<OpenMyPayslipCommand>
{
    /// <summary>Initializes a new instance of the <see cref="OpenMyPayslipCommandValidator"/> class.</summary>
    public OpenMyPayslipCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
            ItalianPayrollRules.RequiredIn(context, command.DocumentKind, "document_kind", ItalianPayrollDocumentKinds.All));
    }
}
