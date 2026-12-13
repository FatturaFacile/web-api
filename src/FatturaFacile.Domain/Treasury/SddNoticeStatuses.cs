// <copyright file="SddNoticeStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Treasury;

/// <summary>The outcomes of an advance notice.</summary>
public static class SddNoticeStatuses
{
    /// <summary>The notice reached the debtor or was handed over as a document.</summary>
    public const string Sent = "sent";

    /// <summary>The notice could not be delivered.</summary>
    public const string Failed = "failed";
}
