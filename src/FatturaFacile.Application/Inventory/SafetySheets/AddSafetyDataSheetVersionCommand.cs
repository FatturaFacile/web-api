// <copyright file="AddSafetyDataSheetVersionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.SafetySheets;

/// <summary>
/// Uploads a revision of a safety data sheet, which becomes the current one; earlier ones stay available (the legacy
/// "SafetyDataSheetController::addVersion"). Hazard classes are stored as written on the sheet.
/// </summary>
/// <param name="Id">The sheet.</param>
/// <param name="File">The uploaded PDF file (required, at most 20 MB).</param>
public sealed record AddSafetyDataSheetVersionCommand(Guid Id, SafetySheetFile? File) : ICommand<SafetyDataSheetVersionDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the revision date (required).
    /// </summary>
    public Optional<DateOnly?> RevisionDate { get; init; }

    /// <summary>
    /// Gets the hazard classes as written on the sheet (required, may be empty).
    /// </summary>
    public Optional<IReadOnlyList<string>?> HazardClasses { get; init; }

    /// <summary>
    /// Gets the signal word (at most 50 characters).
    /// </summary>
    public Optional<string?> SignalWord { get; init; }

    /// <summary>
    /// Gets the notes (at most 2000 characters).
    /// </summary>
    public Optional<string?> Notes { get; init; }
}
