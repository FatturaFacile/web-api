// <copyright file="LetterIssues.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Tools.Letters;

/// <summary>Why a letter cannot be printed yet; the client translates the codes.</summary>
public static class LetterIssues
{
    /// <summary>The sender has no name.</summary>
    public const string SenderIncomplete = "sender_incomplete";

    /// <summary>The recipient lacks a name, postal code or town.</summary>
    public const string RecipientIncomplete = "recipient_incomplete";

    /// <summary>The letter has no date.</summary>
    public const string DateMissing = "date_missing";

    /// <summary>The letter has neither a subject nor a text.</summary>
    public const string ContentMissing = "content_missing";
}
