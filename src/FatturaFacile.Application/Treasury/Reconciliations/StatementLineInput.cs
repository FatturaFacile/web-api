// <copyright file="StatementLineInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;

namespace FatturaFacile.Application.Treasury.Reconciliations;

/// <summary>
/// One movement of a bank statement sent as JSON, as it was sent (the validator answers like the Laravel form request).
/// </summary>
/// <param name="BookingDate">The booking date, the date of the statement when left out.</param>
/// <param name="ValueDate">The value date, the date of the statement when left out.</param>
/// <param name="Amount">The amount: positive is a credit, negative a debit.</param>
/// <param name="BankReference">The reference of the movement in the books of the bank.</param>
/// <param name="CustomerReference">The reference the payer gave.</param>
/// <param name="CounterpartyName">The name of the counterpart.</param>
/// <param name="CounterpartyIban">The IBAN of the counterpart.</param>
/// <param name="RemittanceInformation">The remittance information.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The fields of the Laravel request.")]
public sealed record StatementLineInput(
    DateOnly? BookingDate,
    DateOnly? ValueDate,
    decimal? Amount,
    string? BankReference,
    string? CustomerReference,
    string? CounterpartyName,
    string? CounterpartyIban,
    string? RemittanceInformation);
