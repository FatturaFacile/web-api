// <copyright file="OneClickRequisitionActionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Buying.Requisitions;

/// <summary>
/// Approves or rejects a requisition with the signed single-use token of the approval email or push notification
/// ("POST .../purchase-requisitions/one-click-action", no session).
/// </summary>
/// <param name="Token">The signed token.</param>
/// <param name="Action">"approve" or "reject".</param>
/// <param name="Comment">The comment (required to reject).</param>
/// <param name="IpAddress">The caller address.</param>
/// <param name="UserAgent">The caller agent.</param>
public sealed record OneClickRequisitionActionCommand(string? Token, string? Action, string? Comment = null, string? IpAddress = null, string? UserAgent = null) : ICommand<RequisitionDto>;
