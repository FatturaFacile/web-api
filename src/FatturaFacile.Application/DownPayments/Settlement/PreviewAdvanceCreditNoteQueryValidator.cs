// <copyright file="PreviewAdvanceCreditNoteQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.DownPayments.Common;
using FluentValidation;

namespace FatturaFacile.Application.DownPayments.Settlement;

/// <summary>
/// Validates <see cref="PreviewAdvanceCreditNoteQuery"/> (Laravel "AdvanceCreditNoteRequest").
/// </summary>
public sealed class PreviewAdvanceCreditNoteQueryValidator : AbstractValidator<PreviewAdvanceCreditNoteQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="PreviewAdvanceCreditNoteQueryValidator"/> class.
    /// </summary>
    public PreviewAdvanceCreditNoteQueryValidator()
    {
        this.Check((query, failures) => CreditNoteRules.Check(failures, query.Credit));
    }
}
