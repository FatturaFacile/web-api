// <copyright file="UpdateSerialWarrantyCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Serials;

/// <summary>
/// Overrides or extends the warranty of a serial number (the legacy "StockSerialController::updateWarranty"); a field that is not sent
/// stays as it is. A warranty that starts without an end ends after the warranty months.
/// </summary>
/// <param name="Id">The serial number record.</param>
public sealed record UpdateSerialWarrantyCommand(Guid Id) : ICommand<StockSerialDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the warranty period in months (1 to 240).
    /// </summary>
    public Optional<int?> WarrantyMonths { get; init; }

    /// <summary>
    /// Gets the start of the warranty.
    /// </summary>
    public Optional<DateOnly?> WarrantyStartDate { get; init; }

    /// <summary>
    /// Gets the end of the warranty.
    /// </summary>
    public Optional<DateOnly?> WarrantyEndDate { get; init; }

    /// <summary>
    /// Gets the warranty terms (at most 2000 characters).
    /// </summary>
    public Optional<string?> WarrantyTerms { get; init; }

    /// <summary>
    /// Gets the notes (at most 2000 characters).
    /// </summary>
    public Optional<string?> Notes { get; init; }
}
