// <copyright file="TransportResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Communication;

/// <summary>The outcome of a driver.</summary>
/// <param name="Status">The delivery status.</param>
/// <param name="Reference">The reference of the provider.</param>
/// <param name="Error">Why it failed.</param>
public sealed record TransportResult(string Status, string? Reference = null, string? Error = null);
