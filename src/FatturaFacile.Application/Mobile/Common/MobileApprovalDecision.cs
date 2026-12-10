// <copyright file="MobileApprovalDecision.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Mobile.Common;

/// <summary>
/// The decision of a user on an approval step, taken from the mobile app.
/// </summary>
/// <param name="UserId">The deciding user.</param>
/// <param name="StepId">The step.</param>
/// <param name="Decision">"approved" or "rejected".</param>
/// <param name="Comment">The comment of the decision.</param>
/// <param name="IdempotencyKey">The key that makes a retry safe.</param>
/// <param name="IpAddress">The address of the caller.</param>
/// <param name="UserAgent">What the audit trail records as the client ("mobile:platform:device").</param>
public sealed record MobileApprovalDecision(Guid UserId, Guid StepId, string Decision, string? Comment, string? IdempotencyKey, string? IpAddress, string UserAgent);
