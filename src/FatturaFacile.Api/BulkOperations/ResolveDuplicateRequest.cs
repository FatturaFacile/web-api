// <copyright file="ResolveDuplicateRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.BulkOperations;

/// <summary>The decision on a parked duplicate.</summary>
/// <param name="Action">"merge", "keep_both" or "dismiss".</param>
public sealed record ResolveDuplicateRequest(string? Action);
