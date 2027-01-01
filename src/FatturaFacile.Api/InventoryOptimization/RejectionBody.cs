// <copyright file="RejectionBody.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.InventoryOptimization;

/// <summary>The reason of a rejection.</summary>
/// <param name="Reason">The reason.</param>
public sealed record RejectionBody(string? Reason);
