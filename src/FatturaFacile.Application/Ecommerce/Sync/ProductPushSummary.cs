// <copyright file="ProductPushSummary.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ecommerce.Sync;

/// <summary>
/// The outcome of publishing the catalogue.
/// </summary>
/// <param name="Created">The products created on the shop.</param>
/// <param name="Variants">The variants created on the shop.</param>
/// <param name="Skipped">The products that were already on the shop.</param>
public sealed record ProductPushSummary(int Created, int Variants, int Skipped);
