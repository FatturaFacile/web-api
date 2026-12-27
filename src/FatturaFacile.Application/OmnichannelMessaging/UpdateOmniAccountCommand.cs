// <copyright file="UpdateOmniAccountCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>Changes an account; the channel type never changes.</summary>
/// <param name="Id">The account.</param>
/// <param name="Input">The members.</param>
public sealed record UpdateOmniAccountCommand(Guid Id, OmniAccountInput Input) : ICommand<OmniAccountDto>, ITransactionalRequest;
