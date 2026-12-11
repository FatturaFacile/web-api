// <copyright file="CreateSafetyDataSheetCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.SafetySheets;

/// <summary>
/// Creates the safety data sheet of a product in one language (the legacy "SafetyDataSheetController::store"); its file arrives as a
/// first revision.
/// </summary>
public sealed record CreateSafetyDataSheetCommand : ICommand<SafetyDataSheetDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the product (required).
    /// </summary>
    public Optional<Guid?> ProductId { get; init; }

    /// <summary>
    /// Gets the language code (required, at most 5 characters, one sheet per product and language).
    /// </summary>
    public Optional<string?> Language { get; init; }

    /// <summary>
    /// Gets the title (required, at most 200 characters).
    /// </summary>
    public Optional<string?> Title { get; init; }
}
