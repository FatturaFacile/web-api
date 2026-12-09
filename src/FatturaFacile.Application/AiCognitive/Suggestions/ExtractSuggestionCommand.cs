// <copyright file="ExtractSuggestionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AiCognitive.Suggestions;

/// <summary>
/// Reads an unstructured text (customer e-mail, RFQ, supplier delivery note, support message) into a draft sales quote, purchase
/// order, support ticket or contact with field level confidences (Laravel "ExecuteCognitivePipelineCommand"). The draft is executed
/// at once when the tenant policy allows it, otherwise it enters the review queue.
/// </summary>
public sealed record ExtractSuggestionCommand : ICommand<SuggestionDto>
{
    /// <summary>Gets the types of source a text may come from.</summary>
    public static IReadOnlyList<string> SourceTypes { get; } = ["email", "rfq", "delivery_note", "support_ticket", "document"];

    /// <summary>Gets the languages of the output.</summary>
    public static IReadOnlyList<string> Locales { get; } = ["it", "en", "de", "fr"];

    /// <summary>Gets the kind of draft, one of the draft entities (required).</summary>
    public Optional<string?> Kind { get; init; }

    /// <summary>Gets the type of the source, one of <see cref="SourceTypes"/> (required).</summary>
    public Optional<string?> SourceType { get; init; }

    /// <summary>Gets the text to read, from 10 to 20000 characters (required).</summary>
    public Optional<string?> Text { get; init; }

    /// <summary>Gets the reference of the source.</summary>
    public Optional<string?> SourceReference { get; init; }

    /// <summary>
    /// Gets the language of the output, one of <see cref="Locales"/>. It is accepted and validated; the per-tenant prompt templates that
    /// would use it are not ported yet.
    /// </summary>
    public Optional<string?> Locale { get; init; }
}
