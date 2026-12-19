// <copyright file="ListApprovalStepsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>Lists the approval steps of a request; the managers, the approvers of its steps and the employee of the request may see them.</summary>
/// <param name="Id">The request.</param>
public sealed record ListApprovalStepsQuery(Guid Id) : IRequest<IReadOnlyList<LmApprovalStepDto>>;
