// <copyright file="EcommerceImportResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ecommerce.Sync;

/// <summary>
/// The outcome of importing one shop order.
/// </summary>
/// <param name="Status">One of <see cref="EcommerceImportStatuses"/>.</param>
/// <param name="OrderId">The sales order, when there is one.</param>
public sealed record EcommerceImportResult(string Status, Guid? OrderId);
