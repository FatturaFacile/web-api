// <copyright file="ReleaseCustomerHoldCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Crm;

namespace FatturaFacile.Application.Sales.Receivables.Credit;

/// <summary>
/// Validates <see cref="ReleaseCustomerHoldCommand"/>: the notes are at most 2000 characters.
/// </summary>
public sealed class ReleaseCustomerHoldCommandValidator : OptionalFieldValidator<ReleaseCustomerHoldCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ReleaseCustomerHoldCommandValidator"/> class.
    /// </summary>
    public ReleaseCustomerHoldCommandValidator()
    {
        Text(c => c.Notes, "notes", CreditWireValues.NoteMaxLength);
    }
}
