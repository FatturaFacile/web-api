// <copyright file="QueryCopilotCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AiCognitive.Copilot;

/// <summary>
/// Asks the ERP copilot a question (Laravel "AiCopilotController@query"). An analytics question becomes a governed, parameterized,
/// tenant-scoped query; a knowledge question is answered from the company index with source citations.
/// </summary>
public sealed record QueryCopilotCommand : ICommand<CopilotAnswerDto>
{
    /// <summary>The mode that tries analytics first and falls back to knowledge.</summary>
    public const string Auto = "auto";

    /// <summary>The mode that only runs a governed query.</summary>
    public const string Analytics = "analytics";

    /// <summary>The mode that only answers from the index.</summary>
    public const string Knowledge = "knowledge";

    /// <summary>Gets the modes a question may ask for.</summary>
    public static IReadOnlyList<string> Modes { get; } = [Auto, Analytics, Knowledge];

    /// <summary>Gets the question, from 3 to 2000 characters (required).</summary>
    public Optional<string?> Question { get; init; }

    /// <summary>Gets the mode, one of <see cref="Modes"/>; the default is "auto".</summary>
    public Optional<string?> Mode { get; init; }
}
