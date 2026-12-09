// <copyright file="AiEntity.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AiOrchestrator.Orchestration;

/// <summary>
/// A name or an address the calling module knows to be personal data, so that the guardrail hides it before a hosted call.
/// </summary>
/// <param name="Type">The kind: PERSON, COMPANY or ADDRESS.</param>
/// <param name="Value">The text to hide.</param>
public sealed record AiEntity(string Type, string Value);
