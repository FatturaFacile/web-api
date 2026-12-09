// <copyright file="IndexRebuildResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AiCognitive.Copilot;

/// <summary>
/// What a rebuild of the knowledge index did.
/// </summary>
/// <param name="Indexed">The chunks that were embedded (new or changed).</param>
/// <param name="Reused">The chunks that kept their vector because the content did not change.</param>
/// <param name="Removed">The chunks whose source no longer exists.</param>
public sealed record IndexRebuildResult(int Indexed, int Reused, int Removed);
