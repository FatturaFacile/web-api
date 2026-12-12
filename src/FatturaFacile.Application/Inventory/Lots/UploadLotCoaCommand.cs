// <copyright file="UploadLotCoaCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.SafetySheets;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Lots;

/// <summary>
/// Stores the certificate of analysis of a lot (the legacy "StockLotController::uploadCoa"): the file replaces an earlier one and the
/// optional certificate reference, certification scheme and date are updated when sent.
/// </summary>
/// <param name="Id">The lot.</param>
/// <param name="File">The uploaded file (PDF, PNG or JPEG, at most 10 MB).</param>
public sealed record UploadLotCoaCommand(Guid Id, SafetySheetFile? File) : ICommand<StockLotDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the reference of the certificate (at most 150 characters).
    /// </summary>
    public Optional<string?> CoaReference { get; init; }

    /// <summary>
    /// Gets the certification scheme (at most 100 characters).
    /// </summary>
    public Optional<string?> CertificationScheme { get; init; }

    /// <summary>
    /// Gets the certification date.
    /// </summary>
    public Optional<DateOnly?> CertificationDate { get; init; }
}
