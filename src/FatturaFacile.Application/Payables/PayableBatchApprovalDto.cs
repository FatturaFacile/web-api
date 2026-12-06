// <copyright file="PayableBatchApprovalDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Payables;

/// <summary>
/// The decision of the CFO on a batch.
/// </summary>
/// <param name="UserName">Who decided.</param>
/// <param name="Decision">"approved" or "rejected".</param>
/// <param name="Reason">The reason of a rejection.</param>
/// <param name="DecidedAt">When (ISO 8601).</param>
public sealed record PayableBatchApprovalDto(string? UserName, string Decision, string? Reason, string? DecidedAt);
