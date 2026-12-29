// <copyright file="IngestOutcome.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>
/// What the ingestion of a fetched item did.
/// </summary>
public enum IngestOutcome
{
    /// <summary>A new message was stored.</summary>
    Created = 0,

    /// <summary>The message was already stored.</summary>
    Duplicate = 1,

    /// <summary>A receipt was attached to a stored message.</summary>
    Receipt = 2,

    /// <summary>A receipt without a message.</summary>
    OrphanReceipt = 3,

    /// <summary>The message is too large.</summary>
    Skipped = 4,
}
