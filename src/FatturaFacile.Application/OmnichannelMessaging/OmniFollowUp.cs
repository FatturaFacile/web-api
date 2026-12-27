// <copyright file="OmniFollowUp.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>Work a callback asks for that runs once the callback is stored: it calls a provider or another module.</summary>
/// <param name="ThreadId">The conversation of a button tap.</param>
/// <param name="ButtonId">The tapped button.</param>
/// <param name="FailedMessageId">A failed message that may need the SMS fallback.</param>
public sealed record OmniFollowUp(Guid? ThreadId = null, string? ButtonId = null, Guid? FailedMessageId = null);
