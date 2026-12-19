// <copyright file="SubmitReportCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Submits a draft or rejected expense report for approval.</summary>
/// <param name="Id">The report.</param>
public sealed record SubmitReportCommand(Guid Id) : ICommand<ExpenseClaimDto>, ITransactionalRequest;
