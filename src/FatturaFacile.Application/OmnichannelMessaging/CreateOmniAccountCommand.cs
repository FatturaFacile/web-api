// <copyright file="CreateOmniAccountCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>Connects an account and gives it the standard templates.</summary>
/// <param name="Input">The members.</param>
public sealed record CreateOmniAccountCommand(OmniAccountInput Input) : ICommand<OmniAccountDto>, ITransactionalRequest;
