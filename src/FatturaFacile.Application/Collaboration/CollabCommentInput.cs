// <copyright file="CollabCommentInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Collaboration;

/// <summary>The content of a new or edited comment.</summary>
/// <param name="Body">The text, at most 5000 characters.</param>
/// <param name="Mentions">The mentioned members, at most 20.</param>
public sealed record CollabCommentInput(string? Body, IReadOnlyList<Guid>? Mentions);
