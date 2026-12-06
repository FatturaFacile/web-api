// <copyright file="RequisitionLogEntry.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Buying.Requisitions;

/// <summary>
/// The values of one entry of the approval history of a requisition.
/// </summary>
/// <param name="StepLevel">The approval tier (0 for the submission and the budget check).</param>
/// <param name="ActorUserId">The acting user.</param>
/// <param name="Action">The action.</param>
/// <param name="Channel">The channel.</param>
/// <param name="Comment">The comment.</param>
/// <param name="IpAddress">The client address.</param>
/// <param name="UserAgent">The client user agent.</param>
/// <param name="Metadata">The JSON metadata.</param>
public sealed record RequisitionLogEntry(int StepLevel, Guid? ActorUserId, string Action, string Channel, string? Comment = null, string? IpAddress = null, string? UserAgent = null, string? Metadata = null);
