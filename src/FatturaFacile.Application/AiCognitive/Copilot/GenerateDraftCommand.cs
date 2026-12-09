// <copyright file="GenerateDraftCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AiCognitive.Copilot;

/// <summary>
/// Drafts a customer e-mail, a payment reminder or a quote cover letter from the facts the user gives (Laravel
/// "AiCopilotController@draft"). The draft is returned for review; nothing is sent.
/// </summary>
public sealed record GenerateDraftCommand : ICommand<DraftDto>
{
    /// <summary>Gets the purpose, one of <see cref="DraftGenerationService.Purposes"/> (required).</summary>
    public Optional<string?> Purpose { get; init; }

    /// <summary>Gets the language, one of <see cref="DraftGenerationService.Locales"/> (required).</summary>
    public Optional<string?> Language { get; init; }

    /// <summary>Gets the facts the draft may use, by name, from 1 to 30 (required).</summary>
    public Optional<IReadOnlyDictionary<string, string?>?> Facts { get; init; }

    /// <summary>Gets an extra instruction of the user, at most 500 characters.</summary>
    public Optional<string?> Instructions { get; init; }
}
