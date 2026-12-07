// <copyright file="Pain001Document.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Banking.Iso20022;

/// <summary>
/// The content of a pain.001 file, ready to be rendered by <see cref="Pain001Builder"/>.
/// </summary>
/// <param name="MessageId">The message identification.</param>
/// <param name="CreatedAt">The creation date and time (UTC).</param>
/// <param name="Version">The pain.001.001 version ("03" or "09").</param>
/// <param name="Scheme">The payment scheme ("it" or "ch").</param>
/// <param name="DebtorName">The name of the debtor.</param>
/// <param name="DebtorIban">The IBAN of the debtor.</param>
/// <param name="Currency">The currency of the transfers.</param>
/// <param name="ExecutionDate">The requested execution date.</param>
/// <param name="Payments">The credit transfers.</param>
public sealed record Pain001Document(
    string MessageId,
    DateTime CreatedAt,
    string Version,
    string Scheme,
    string DebtorName,
    string DebtorIban,
    string Currency,
    DateOnly ExecutionDate,
    IReadOnlyList<Pain001Payment> Payments);
