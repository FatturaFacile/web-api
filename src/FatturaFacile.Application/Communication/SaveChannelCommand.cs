// <copyright file="SaveChannelCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Communication;

/// <summary>Configures a channel.</summary>
/// <param name="Channel">The channel.</param>
/// <param name="Input">The configuration.</param>
public sealed record SaveChannelCommand(string Channel, ChannelInput Input) : ICommand<CommunicationChannelDto>;
