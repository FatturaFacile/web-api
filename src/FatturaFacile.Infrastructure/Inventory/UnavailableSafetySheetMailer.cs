// <copyright file="UnavailableSafetySheetMailer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Inventory.SafetySheets;

namespace FatturaFacile.Infrastructure.Inventory;

/// <summary>
/// Interim <see cref="ISafetySheetMailer"/>: the platform has no mail transport yet, so every attempt fails with a 503 problem and the
/// delivery of the sheets is recorded as failed. Replace it (the registration uses "TryAdd") when a mail transport is available.
/// </summary>
public sealed class UnavailableSafetySheetMailer : ISafetySheetMailer
{
    /// <summary>
    /// The code of the problem raised when no mail transport is configured.
    /// </summary>
    public const string UnavailableCode = "safety_sheet_mail_unavailable";

    /// <inheritdoc/>
    public Task SendAsync(string deliveryNoteNumber, string recipient, IReadOnlyList<SafetySheetFile> sheets, CancellationToken cancellationToken) =>
        Task.FromException(new ServiceUnavailableException(UnavailableCode, "No mail transport is configured to send safety data sheets."));
}
