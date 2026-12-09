// <copyright file="AiPrompt.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AiOrchestrator.Orchestration;

/// <summary>
/// What is sent to a model (Laravel "AiPrompt").
/// </summary>
/// <param name="UserPrompt">The question or instruction.</param>
/// <param name="System">The system instruction, or <see langword="null"/>.</param>
/// <param name="History">The earlier turns.</param>
/// <param name="Images">The images and PDFs.</param>
/// <param name="Temperature">The sampling temperature.</param>
/// <param name="MaxOutputTokens">The longest answer, or <see langword="null"/> for the default of the provider.</param>
/// <param name="Entities">The names and addresses to hide before a hosted call.</param>
public sealed record AiPrompt(
    string UserPrompt,
    string? System = null,
    IReadOnlyList<AiTurn>? History = null,
    IReadOnlyList<AiImage>? Images = null,
    double Temperature = AiPrompt.DefaultTemperature,
    int? MaxOutputTokens = null,
    IReadOnlyList<AiEntity>? Entities = null)
{
    /// <summary>The temperature used when the caller sets none.</summary>
    public const double DefaultTemperature = 0.2;

    /// <summary>Gets the earlier turns, never <see langword="null"/>.</summary>
    public IReadOnlyList<AiTurn> Turns => History ?? [];

    /// <summary>Gets the images, never <see langword="null"/>.</summary>
    public IReadOnlyList<AiImage> Attachments => Images ?? [];

    /// <summary>Gets the entities, never <see langword="null"/>.</summary>
    public IReadOnlyList<AiEntity> KnownEntities => Entities ?? [];

    /// <summary>Gets a copy with another text, system instruction and history.</summary>
    /// <param name="userPrompt">The text.</param>
    /// <param name="system">The system instruction.</param>
    /// <param name="history">The earlier turns.</param>
    /// <returns>The copy.</returns>
    public AiPrompt WithText(string userPrompt, string? system, IReadOnlyList<AiTurn> history) =>
        this with { UserPrompt = userPrompt, System = system, History = history };
}
