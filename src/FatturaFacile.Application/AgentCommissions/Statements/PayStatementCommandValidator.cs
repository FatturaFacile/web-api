// <copyright file="PayStatementCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Crm;

namespace FatturaFacile.Application.AgentCommissions.Statements;

/// <summary>
/// Validates <see cref="PayStatementCommand"/> (the rules of the Laravel "PayStatementRequest"): the reference is at most 120
/// characters long; the day is checked when the body is read.
/// </summary>
public sealed class PayStatementCommandValidator : OptionalFieldValidator<PayStatementCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="PayStatementCommandValidator"/> class.
    /// </summary>
    public PayStatementCommandValidator()
    {
        Text(c => c.Reference, "reference", PayStatementCommand.ReferenceMaxLength);
    }
}
