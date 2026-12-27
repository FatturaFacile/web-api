// <copyright file="ApprovalCardFact.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>A labelled value of a card.</summary>
/// <param name="Label">The label.</param>
/// <param name="Value">The value.</param>
public sealed record ApprovalCardFact(string Label, string Value);
