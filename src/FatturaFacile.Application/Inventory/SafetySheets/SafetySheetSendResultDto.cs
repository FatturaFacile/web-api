// <copyright file="SafetySheetSendResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.SafetySheets;

/// <summary>
/// The outcome of sending the safety data sheets of a delivery note.
/// </summary>
/// <param name="Sent">The number of revisions that went out now.</param>
/// <param name="Status">"sent", "nothing_to_send", "skipped" (the customer has no e-mail address) or "failed" (the mail was refused).</param>
public sealed record SafetySheetSendResultDto(int Sent, string Status)
{
    /// <summary>
    /// The status when nothing was left to send.
    /// </summary>
    public const string NothingToSend = "nothing_to_send";
}
