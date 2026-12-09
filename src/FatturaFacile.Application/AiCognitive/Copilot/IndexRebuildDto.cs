// <copyright file="IndexRebuildDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AiCognitive.Copilot;

/// <summary>
/// The outcome of the request to rebuild the knowledge index.
/// </summary>
/// <param name="Queued">Whether the rebuild is still waiting in a queue; this API embeds in the request, so it is always false.</param>
/// <param name="Indexed">The chunks that were embedded.</param>
/// <param name="Reused">The chunks that kept their vector.</param>
/// <param name="Removed">The chunks whose source no longer exists.</param>
public sealed record IndexRebuildDto(bool Queued, int Indexed, int Reused, int Removed);
