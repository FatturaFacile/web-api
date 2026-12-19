// <copyright file="ExportPayoutCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Hands an approved expense report over to the bank or to the payroll (finance).</summary>
/// <param name="Id">The report.</param>
/// <param name="Channel">The channel: "pain001" or "payroll".</param>
/// <param name="ExecutionDate">The day the payment is executed; today when missing.</param>
public sealed record ExportPayoutCommand(Guid Id, string? Channel, DateOnly? ExecutionDate) : ICommand<ExpenseClaimPayoutDto>, ITransactionalRequest;
