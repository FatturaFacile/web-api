// <copyright file="ParsedDaticert.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.CertifiedMail;

/// <summary>
/// Content of the daticert.xml of a PEC envelope or receipt.
/// </summary>
/// <param name="Type">The "tipo" attribute.</param>
/// <param name="Error">The "errore" attribute.</param>
/// <param name="Identifier">Provider identifier.</param>
/// <param name="MessageId">Original message id.</param>
/// <param name="Issuer">Issuing provider.</param>
/// <param name="IssuedAt">Legal date, UTC.</param>
/// <param name="Subject">Subject.</param>
/// <param name="Sender">Certified sender.</param>
/// <param name="Recipients">Certified recipients.</param>
/// <param name="ReceiptMode">Receipt mode.</param>
/// <param name="Delivery">Delivery address.</param>
public sealed record ParsedDaticert(
    string Type,
    string Error,
    string? Identifier,
    string? MessageId,
    string? Issuer,
    DateTime? IssuedAt,
    string? Subject,
    string? Sender,
    IReadOnlyList<string> Recipients,
    string? ReceiptMode,
    string? Delivery);
