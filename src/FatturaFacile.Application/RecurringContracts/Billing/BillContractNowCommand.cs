// <copyright file="BillContractNowCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.RecurringContracts.Billing;

/// <summary>
/// Invoices the next cycle of a recurring contract at once (Laravel "RecurringContractController::billNow").
/// </summary>
/// <param name="Id">The contract.</param>
public sealed record BillContractNowCommand(Guid Id) : ICommand<BillNowResultDto>, ITransactionalRequest;
