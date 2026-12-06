// <copyright file="RevokeCreditOverrideCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Crm;

namespace FatturaFacile.Application.Sales.Receivables.Credit;

/// <summary>
/// Validates <see cref="RevokeCreditOverrideCommand"/>: the reason is at most 2000 characters.
/// </summary>
public sealed class RevokeCreditOverrideCommandValidator : OptionalFieldValidator<RevokeCreditOverrideCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RevokeCreditOverrideCommandValidator"/> class.
    /// </summary>
    public RevokeCreditOverrideCommandValidator()
    {
        Text(c => c.Reason, "reason", CreditWireValues.NoteMaxLength);
    }
}
