// <copyright file="OptOutOmniConsentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>Opts the recipient of a consent out: later sends on that channel are blocked.</summary>
/// <param name="Id">The consent.</param>
/// <param name="Reason">The reason.</param>
public sealed record OptOutOmniConsentCommand(Guid Id, string? Reason) : ICommand<OmniConsentDto>;
