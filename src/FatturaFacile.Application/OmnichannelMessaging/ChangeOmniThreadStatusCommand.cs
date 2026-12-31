// <copyright file="ChangeOmniThreadStatusCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>Opens, resolves or archives a conversation.</summary>
/// <param name="Id">The conversation.</param>
/// <param name="Status">The new state.</param>
public sealed record ChangeOmniThreadStatusCommand(Guid Id, string? Status) : ICommand<OmniThreadDto>;
