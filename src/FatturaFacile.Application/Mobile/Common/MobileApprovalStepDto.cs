// <copyright file="MobileApprovalStepDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Mobile.Common;

/// <summary>
/// A pending approval step of the inbox.
/// </summary>
/// <param name="Id">The step.</param>
/// <param name="InstanceId">The workflow instance the step belongs to.</param>
/// <param name="Title">What is to be approved.</param>
/// <param name="Status">The status of the step.</param>
/// <param name="AssignedUserId">The user the step is assigned to.</param>
/// <param name="AssignedRole">The role the step is assigned to.</param>
/// <param name="DueAt">When the decision is due.</param>
public sealed record MobileApprovalStepDto(Guid Id, Guid InstanceId, string? Title, string Status, Guid? AssignedUserId, string? AssignedRole, DateTime? DueAt);
