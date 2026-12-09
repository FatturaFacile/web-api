// <copyright file="DispatchEntityInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AiOrchestrator.Dispatch;

/// <summary>
/// A name or an address to hide before a hosted call, as sent.
/// </summary>
/// <param name="Type">PERSON, COMPANY or ADDRESS.</param>
/// <param name="Value">The text.</param>
public sealed record DispatchEntityInput(string? Type, string? Value);
