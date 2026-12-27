// <copyright file="DeleteCommentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Collaboration;

/// <summary>Deletes a comment; its author, an owner or an administrator may.</summary>
/// <param name="Id">The comment.</param>
public sealed record DeleteCommentCommand(Guid Id) : ICommand<bool>;
