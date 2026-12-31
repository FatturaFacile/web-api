// <copyright file="CreateTagCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Collaboration;

/// <summary>Creates a tag of the company.</summary>
/// <param name="Input">The tag.</param>
public sealed record CreateTagCommand(CollabTagInput Input) : ICommand<CollabTagDto>;
