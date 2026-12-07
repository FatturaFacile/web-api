// <copyright file="BankLineMatch.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Banking.Statements;

/// <summary>
/// The outcome of looking for the invoice a bank statement line pays: either the one invoice that can be booked, or the exception
/// that tells why the line needs a human.
/// </summary>
/// <param name="DocumentType">"invoice" or "passive_invoice" for a match, otherwise <see langword="null"/>.</param>
/// <param name="DocumentId">The invoice of a match, or the one an exception suggests.</param>
/// <param name="ExceptionCode">The exception code, or <see langword="null"/> for a match.</param>
public sealed record BankLineMatch(string? DocumentType, Guid? DocumentId, string? ExceptionCode)
{
    /// <summary>
    /// Gets a value indicating whether the line can be booked on the invoice.
    /// </summary>
    public bool IsMatch => ExceptionCode is null;

    /// <summary>
    /// Builds the outcome of a line that can be booked.
    /// </summary>
    /// <param name="documentType">"invoice" or "passive_invoice".</param>
    /// <param name="documentId">The invoice.</param>
    /// <returns>The match.</returns>
    public static BankLineMatch Matched(string documentType, Guid documentId) => new(documentType, documentId, ExceptionCode: null);

    /// <summary>
    /// Builds the outcome of a line that needs a human.
    /// </summary>
    /// <param name="code">The exception code.</param>
    /// <param name="candidateId">The invoice the exception suggests, if any.</param>
    /// <returns>The exception.</returns>
    public static BankLineMatch Exception(string code, Guid? candidateId = null) => new(DocumentType: null, candidateId, code);
}
