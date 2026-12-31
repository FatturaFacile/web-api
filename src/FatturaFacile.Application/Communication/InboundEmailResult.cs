// <copyright file="InboundEmailResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Communication;

/// <summary>The answer to an inbound e-mail webhook call.</summary>
/// <param name="Outcome">One of <see cref="InboundEmailOutcomes"/>.</param>
/// <param name="Message">The recorded message of an accepted call.</param>
public sealed record InboundEmailResult(string Outcome, ConversationMessageDto? Message = null);
