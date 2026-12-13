// <copyright file="Pain008Message.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;

namespace FatturaFacile.Application.Treasury.SddCollections;

/// <summary>The content of a pain.008 file.</summary>
/// <param name="MessageId">The message id.</param>
/// <param name="CreatedAt">The creation time.</param>
/// <param name="Scheme">CORE or B2B.</param>
/// <param name="CollectionDate">The collection date.</param>
/// <param name="CreditorName">The creditor.</param>
/// <param name="CreditorIban">The creditor IBAN.</param>
/// <param name="CreditorBic">The creditor BIC.</param>
/// <param name="CreditorIdentifier">The creditor identifier.</param>
/// <param name="Cuc">The CBI identifier of the initiating party.</param>
/// <param name="Transactions">The debits.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The header of the file.")]
public sealed record Pain008Message(
    string MessageId,
    DateTime CreatedAt,
    string Scheme,
    DateOnly CollectionDate,
    string CreditorName,
    string CreditorIban,
    string? CreditorBic,
    string CreditorIdentifier,
    string? Cuc,
    IReadOnlyList<Pain008Transaction> Transactions);
