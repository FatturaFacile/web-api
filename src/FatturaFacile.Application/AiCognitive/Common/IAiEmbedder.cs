// <copyright file="IAiEmbedder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AiCognitive.Common;

/// <summary>
/// Turns a text into the vector the knowledge index ranks by. The default implementation is local (feature hashing, nothing leaves the
/// installation); a deployment may replace it with a hosted embedding model.
/// </summary>
public interface IAiEmbedder
{
    /// <summary>Gets the name of the embedding model, stored with every vector.</summary>
    public string Model { get; }

    /// <summary>Embeds a text.</summary>
    /// <param name="text">The text.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The vector.</returns>
    public Task<IReadOnlyList<double>> EmbedAsync(string text, CancellationToken cancellationToken);
}
