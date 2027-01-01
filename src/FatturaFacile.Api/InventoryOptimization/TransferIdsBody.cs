// <copyright file="TransferIdsBody.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.InventoryOptimization;

/// <summary>The suggestions to approve.</summary>
/// <param name="Ids">The ids.</param>
public sealed record TransferIdsBody(IReadOnlyList<Guid>? Ids);
