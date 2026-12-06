// <copyright file="SubmitRequisitionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Buying.Requisitions;

/// <summary>
/// Submits a requisition: budget check, then the approval chain ("POST .../purchase-requisitions/{id}/submit" and
/// ".../requisitions/{id}/submit-approval").
/// </summary>
/// <param name="Id">The requisition.</param>
/// <param name="Channel">The channel ("web" or "mobile"), "web" when omitted.</param>
/// <param name="AcknowledgeBudgetWarning">Whether the requester acknowledges a budget warning.</param>
/// <param name="IpAddress">The client address.</param>
/// <param name="UserAgent">The client user agent.</param>
/// <param name="Legacy">Whether the legacy rules apply (a rejected requisition can be resubmitted).</param>
public sealed record SubmitRequisitionCommand(Guid Id, string? Channel = null, bool AcknowledgeBudgetWarning = false, string? IpAddress = null, string? UserAgent = null, bool Legacy = false)
    : ICommand<SubmitRequisitionResult>, ITransactionalRequest;
