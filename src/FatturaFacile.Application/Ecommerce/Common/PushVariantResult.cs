// <copyright file="PushVariantResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ecommerce.Common;

/// <summary>
/// The ids a shop gave to a published variant.
/// </summary>
/// <param name="LocalId">The variant in the ERP.</param>
/// <param name="RemoteId">The variant in the shop.</param>
/// <param name="Extra">The platform specific ids (parent product, inventory item, stock record).</param>
public sealed record PushVariantResult(Guid LocalId, string RemoteId, IReadOnlyDictionary<string, string?> Extra);
