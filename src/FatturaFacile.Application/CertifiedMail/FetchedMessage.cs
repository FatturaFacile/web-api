// <copyright file="FetchedMessage.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>
/// A message read from a mailbox.
/// </summary>
/// <param name="Raw">The raw MIME bytes, empty when the item carries only receipts.</param>
/// <param name="Uid">The IMAP UID.</param>
/// <param name="Receipts">Receipts of the platform.</param>
public sealed record FetchedMessage(ReadOnlyMemory<byte> Raw, long? Uid, IReadOnlyList<PlatformReceipt> Receipts);
