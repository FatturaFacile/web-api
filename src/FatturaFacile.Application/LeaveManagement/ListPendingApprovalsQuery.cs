// <copyright file="ListPendingApprovalsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>Lists the approval steps that wait for the current user, as approver or as substitute: the open step of each request.</summary>
public sealed record ListPendingApprovalsQuery : IRequest<IReadOnlyList<LmApprovalStepDto>>;
