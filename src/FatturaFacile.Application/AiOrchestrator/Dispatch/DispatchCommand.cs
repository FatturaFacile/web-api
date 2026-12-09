// <copyright file="DispatchCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AiOrchestrator.Dispatch;

/// <summary>
/// Sends a prompt, or the texts to embed, to the model routed for a capability (Laravel "DispatchUnifiedLlmPromptCommand"). The
/// routing policy, the residency mode, the monthly budget, the privacy guardrail and the failover apply. Send an "Idempotency-Key"
/// header so that a retry does not call the model, and does not bill it, twice.
/// </summary>
public sealed record DispatchCommand : ICommand<DispatchResultDto>
{
    /// <summary>Gets the maximum length of the prompt.</summary>
    public const int PromptMaxLength = 100_000;

    /// <summary>Gets the maximum length of the system instruction.</summary>
    public const int SystemMaxLength = 20_000;

    /// <summary>Gets the maximum length of one text to embed.</summary>
    public const int TextMaxLength = 20_000;

    /// <summary>Gets the maximum length of the base64 content of an image.</summary>
    public const int ImageMaxLength = 14_000_000;

    /// <summary>Gets the media types of the images.</summary>
    public static IReadOnlyList<string> MimeTypes { get; } = ["image/png", "image/jpeg", "image/webp", "image/gif", "application/pdf"];

    /// <summary>Gets the roles of an earlier turn.</summary>
    public static IReadOnlyList<string> Roles { get; } = ["user", "assistant"];

    /// <summary>Gets the kinds of entity.</summary>
    public static IReadOnlyList<string> EntityTypes { get; } = ["PERSON", "COMPANY", "ADDRESS"];

    /// <summary>Gets the capability (required).</summary>
    public string? TaskCapability { get; init; }

    /// <summary>Gets the prompt; required unless the capability is the embedding one.</summary>
    public string? Prompt { get; init; }

    /// <summary>Gets the system instruction.</summary>
    public string? System { get; init; }

    /// <summary>Gets the earlier turns of the conversation, at most 50.</summary>
    public IReadOnlyList<DispatchTurnInput>? History { get; init; }

    /// <summary>Gets the images and PDFs, at most 8.</summary>
    public IReadOnlyList<DispatchImageInput>? Images { get; init; }

    /// <summary>Gets the texts to embed, at most 100.</summary>
    public IReadOnlyList<string>? Texts { get; init; }

    /// <summary>Gets the sampling temperature from 0 to 2 (default 0.2).</summary>
    public decimal? Temperature { get; init; }

    /// <summary>Gets the longest answer, from 1 to 32000 tokens.</summary>
    public int? MaxOutputTokens { get; init; }

    /// <summary>Gets the names and addresses to hide before a hosted call, at most 100.</summary>
    public IReadOnlyList<DispatchEntityInput>? Entities { get; init; }
}
