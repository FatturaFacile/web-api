// <copyright file="QualityEvidencePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Quality.Evidence;
using FluentValidation;

namespace FatturaFacile.Api.Quality;

/// <summary>Reads the bodies of the evidence.</summary>
public static class QualityEvidencePayload
{
    /// <summary>Reads an uploaded file, at most one byte beyond the limit.</summary>
    /// <param name="file">The part.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file, or null when no file was sent.</returns>
    public static async Task<EvidenceFile?> ReadFileAsync(IFormFile? file, CancellationToken cancellationToken)
    {
        if (file is null)
        {
            return null;
        }

        var buffer = new byte[(int)Math.Min(file.Length, EvidenceFormats.MaxBytes + 1L)];
        var stream = file.OpenReadStream();
        await using (stream.ConfigureAwait(false))
        {
            await stream.ReadExactlyAsync(buffer, cancellationToken).ConfigureAwait(false);
        }

        return new EvidenceFile(file.FileName, buffer);
    }

    /// <summary>Reads a new caption.</summary>
    /// <param name="id">The evidence.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateEvidenceCommand> CaptionAsync(Guid id, JsonElement body, IValidator<UpdateEvidenceCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateEvidenceCommand(id, reader.ReadString(body, "caption"));
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }
}
