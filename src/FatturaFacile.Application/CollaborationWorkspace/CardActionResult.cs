// <copyright file="CardActionResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>The answer to a click on a card.</summary>
/// <param name="Outcome">One of <see cref="CardActionOutcomes"/>.</param>
/// <param name="Message">The localised explanation.</param>
/// <param name="Card">The replacement card, when the message changes.</param>
public sealed record CardActionResult(string Outcome, string Message, ApprovalCardContent? Card = null);
