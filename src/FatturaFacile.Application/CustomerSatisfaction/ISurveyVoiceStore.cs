// <copyright file="ISurveyVoiceStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CustomerSatisfaction;

/// <summary>
/// Keeps the voice notes of the survey answers.
/// </summary>
public interface ISurveyVoiceStore
{
    /// <summary>Stores a voice note.</summary>
    /// <param name="path">The relative path.</param>
    /// <param name="content">The audio.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task SaveAsync(string path, ReadOnlyMemory<byte> content, CancellationToken cancellationToken);

    /// <summary>Deletes a voice note; a missing file is not an error.</summary>
    /// <param name="path">The relative path.</param>
    public void Delete(string path);

    /// <summary>Reads a voice note.</summary>
    /// <param name="path">The relative path.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The audio, or null when it is gone.</returns>
    public Task<byte[]?> ReadAsync(string path, CancellationToken cancellationToken);
}
