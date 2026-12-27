// <copyright file="AssignOmniThreadCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>Assigns a conversation to a member, or releases it.</summary>
/// <param name="Id">The conversation.</param>
/// <param name="Input">The operator.</param>
public sealed record AssignOmniThreadCommand(Guid Id, OmniAssignInput Input) : ICommand<OmniThreadDto>;
