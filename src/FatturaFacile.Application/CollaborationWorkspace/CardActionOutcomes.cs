// <copyright file="CardActionOutcomes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>What a click on a card led to.</summary>
public static class CardActionOutcomes
{
    /// <summary>The decision was recorded.</summary>
    public const string Processed = "processed";

    /// <summary>The card was not waiting any more.</summary>
    public const string AlreadyActioned = "already_actioned";

    /// <summary>The person may not decide.</summary>
    public const string NotAllowed = "not_allowed";

    /// <summary>The person has not linked the account.</summary>
    public const string IdentityNotLinked = "identity_not_linked";

    /// <summary>There is no such card.</summary>
    public const string NotFound = "not_found";
}
