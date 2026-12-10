// <copyright file="DeleteProductVariantCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Variants;

/// <summary>
/// Deletes a variant that nothing refers to (no stock movement, document line or other row).
/// </summary>
/// <param name="VariantId">The variant.</param>
public sealed record DeleteProductVariantCommand(Guid VariantId) : ICommand<bool>, ITransactionalRequest;
