// <copyright file="UpdateTagCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Collaboration;

/// <summary>Renames or recolours a tag.</summary>
/// <param name="Id">The tag.</param>
/// <param name="Input">The changes.</param>
public sealed record UpdateTagCommand(Guid Id, CollabTagInput Input) : ICommand<CollabTagDto>;
