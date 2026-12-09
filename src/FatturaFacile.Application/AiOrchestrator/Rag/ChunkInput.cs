// <copyright file="ChunkInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AiOrchestrator.Rag;

/// <summary>
/// A chunk of text with its vector, ready to be stored.
/// </summary>
/// <param name="Text">The text.</param>
/// <param name="Vector">The vector, already padded to the dimension of the store.</param>
public sealed record ChunkInput(string Text, IReadOnlyList<double> Vector);
