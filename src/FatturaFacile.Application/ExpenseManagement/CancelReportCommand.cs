// <copyright file="CancelReportCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Cancels an expense report that is not paid yet.</summary>
/// <param name="Id">The report.</param>
public sealed record CancelReportCommand(Guid Id) : ICommand<ExpenseClaimDto>, ITransactionalRequest;
