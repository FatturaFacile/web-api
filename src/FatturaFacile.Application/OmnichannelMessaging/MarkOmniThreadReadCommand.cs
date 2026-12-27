// <copyright file="MarkOmniThreadReadCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>Marks a conversation as read.</summary>
/// <param name="Id">The conversation.</param>
public sealed record MarkOmniThreadReadCommand(Guid Id) : ICommand<OmniThreadDto>;
