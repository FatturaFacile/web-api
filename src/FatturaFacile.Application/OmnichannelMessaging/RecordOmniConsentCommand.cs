// <copyright file="RecordOmniConsentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>Records the opt-in of a number for a channel.</summary>
/// <param name="Input">The consent.</param>
public sealed record RecordOmniConsentCommand(OmniConsentInput Input) : ICommand<OmniConsentDto>;
