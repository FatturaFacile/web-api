// <copyright file="TestChannelCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Communication;

/// <summary>Sends a short test message through a channel.</summary>
/// <param name="Channel">The channel.</param>
/// <param name="Recipient">The recipient.</param>
public sealed record TestChannelCommand(string Channel, string? Recipient) : ICommand<DeliveryLogDto>;
