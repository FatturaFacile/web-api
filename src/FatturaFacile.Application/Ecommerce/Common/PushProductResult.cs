// <copyright file="PushProductResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ecommerce.Common;

/// <summary>
/// The ids a shop gave to a published product and its variants.
/// </summary>
/// <param name="LocalId">The product in the ERP.</param>
/// <param name="RemoteId">The product in the shop.</param>
/// <param name="Extra">The platform specific ids.</param>
/// <param name="Variants">The variants.</param>
public sealed record PushProductResult(Guid LocalId, string RemoteId, IReadOnlyDictionary<string, string?> Extra, IReadOnlyList<PushVariantResult> Variants);
