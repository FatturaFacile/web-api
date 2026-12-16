// <copyright file="CreditDunningChannels.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.CreditManagement;

/// <summary>The channels a dunning step reaches the customer by.</summary>
public static class CreditDunningChannels
{
    /// <summary>An e-mail.</summary>
    public const string Email = "email";

    /// <summary>A letter.</summary>
    public const string Letter = "letter";

    /// <summary>A phone call.</summary>
    public const string Phone = "phone";

    /// <summary>A registered letter.</summary>
    public const string RegisteredLetter = "registered_letter";

    /// <summary>A legal action.</summary>
    public const string Legal = "legal";

    /// <summary>Gets every channel.</summary>
    public static IReadOnlyList<string> All { get; } = [Email, Letter, Phone, RegisteredLetter, Legal];
}
