// <copyright file="ContactStatementLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Crm.Insights;

/// <summary>
/// A movement of the account statement of a contact.
/// </summary>
/// <param name="Date">The movement date.</param>
/// <param name="DocumentType">The kind of document ("invoice", "credit_note", "payment").</param>
/// <param name="Reference">The document number or payment reference.</param>
/// <param name="Debit">The amount owed by the contact.</param>
/// <param name="Credit">The amount settled by the contact.</param>
/// <param name="Balance">The running balance after the movement.</param>
public sealed record ContactStatementLine(
    DateTime Date,
    string DocumentType,
    string Reference,
    [property: FixedScaleDecimal(2)] decimal Debit,
    [property: FixedScaleDecimal(2)] decimal Credit,
    [property: FixedScaleDecimal(2)] decimal Balance);
