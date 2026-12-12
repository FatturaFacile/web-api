// <copyright file="SendSafetySheetsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.SafetySheets;

/// <summary>
/// Sends the current safety data sheets of the products on a delivery note that have not gone out with it yet (the legacy
/// "SafetyDataSheetService::sendForDelivery"). The outcome is recorded per revision; a revision that was already sent is skipped.
/// </summary>
/// <param name="DeliveryNoteId">The delivery note.</param>
public sealed record SendSafetySheetsCommand(Guid DeliveryNoteId) : ICommand<SafetySheetSendResultDto>, ITransactionalRequest;
