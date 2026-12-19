// <copyright file="ApproveReportCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Approves a submitted expense report.</summary>
/// <param name="Id">The report.</param>
/// <param name="ApprovedAmount">The amount approved; the reimbursable amount when missing.</param>
/// <param name="Comment">The comment of the approver.</param>
public sealed record ApproveReportCommand(Guid Id, decimal? ApprovedAmount, string? Comment) : ICommand<ExpenseClaimDto>, ITransactionalRequest;
