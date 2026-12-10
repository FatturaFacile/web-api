// <copyright file="DecideApprovalCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Mobile.Common;

namespace FatturaFacile.Application.Mobile.Approvals;

/// <summary>
/// Approves or rejects a pending step from the push banner or the swipe gesture; it needs a registered device (Laravel
/// "MobileApprovalController@decide").
/// </summary>
/// <param name="StepId">The step.</param>
/// <param name="Decision">"approved" or "rejected".</param>
/// <param name="Comment">The comment of the decision.</param>
/// <param name="IdempotencyKey">The key that makes a retry safe: the body field, else the "Idempotency-Key" header.</param>
public sealed record DecideApprovalCommand(Guid StepId, string? Decision, string? Comment, string? IdempotencyKey) : ICommand<MobileApprovalOutcome>, ITransactionalRequest;
