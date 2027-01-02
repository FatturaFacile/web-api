// <copyright file="PayReimbursementCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Reimbursements;

/// <summary>Pays an approved reimbursement and posts it to the general ledger.</summary>
/// <param name="Id">The reimbursement.</param>
/// <param name="PaidOn">When the money left.</param>
/// <param name="PaymentMethod">Cash or bank.</param>
public sealed record PayReimbursementCommand(Guid Id, DateOnly? PaidOn, string? PaymentMethod) : IRequest<ReimbursementDto>;
