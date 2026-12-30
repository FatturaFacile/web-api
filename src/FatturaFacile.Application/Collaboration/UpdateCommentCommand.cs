// <copyright file="UpdateCommentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Collaboration;

/// <summary>Edits a comment of the signed-in member; only newly mentioned members are notified.</summary>
/// <param name="Id">The comment.</param>
/// <param name="Input">The new content.</param>
public sealed record UpdateCommentCommand(Guid Id, CollabCommentInput Input) : ICommand<CollabCommentDto>;
