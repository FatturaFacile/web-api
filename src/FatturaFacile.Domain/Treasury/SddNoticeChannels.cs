// <copyright file="SddNoticeChannels.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Treasury;

/// <summary>The ways an advance notice reaches the debtor.</summary>
public static class SddNoticeChannels
{
    /// <summary>E-mail to the customer.</summary>
    public const string Email = "email";

    /// <summary>Stated on a document (invoice, contract) the debtor receives.</summary>
    public const string Document = "document";

    /// <summary>Gets every channel.</summary>
    public static IReadOnlyList<string> All { get; } = [Email, Document];
}
