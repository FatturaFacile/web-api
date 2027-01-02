// <copyright file="DecideReimbursementCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Reimbursements;

/// <summary>Approves or rejects a reimbursement.</summary>
/// <param name="Id">The reimbursement.</param>
/// <param name="Approved">The decision.</param>
/// <param name="Reason">Why it is rejected.</param>
public sealed record DecideReimbursementCommand(Guid Id, bool? Approved, string? Reason) : IRequest<ReimbursementDto>;
