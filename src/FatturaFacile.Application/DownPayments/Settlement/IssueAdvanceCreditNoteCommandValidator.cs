// <copyright file="IssueAdvanceCreditNoteCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.DownPayments.Common;
using FluentValidation;

namespace FatturaFacile.Application.DownPayments.Settlement;

/// <summary>
/// Validates <see cref="IssueAdvanceCreditNoteCommand"/> (Laravel "AdvanceCreditNoteRequest").
/// </summary>
public sealed class IssueAdvanceCreditNoteCommandValidator : AbstractValidator<IssueAdvanceCreditNoteCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="IssueAdvanceCreditNoteCommandValidator"/> class.
    /// </summary>
    public IssueAdvanceCreditNoteCommandValidator()
    {
        this.Check((command, failures) => CreditNoteRules.Check(failures, command.Credit));
    }
}
