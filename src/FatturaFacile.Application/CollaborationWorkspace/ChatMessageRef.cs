// <copyright file="ChatMessageRef.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>A message posted on a platform.</summary>
/// <param name="ChannelId">The channel or chat.</param>
/// <param name="MessageId">The message.</param>
public sealed record ChatMessageRef(string ChannelId, string MessageId);
