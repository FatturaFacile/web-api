// <copyright file="DeleteLineCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Removes a line (and its mileage claim) from a draft or rejected expense report.</summary>
/// <param name="ReportId">The report.</param>
/// <param name="LineId">The line.</param>
public sealed record DeleteLineCommand(Guid ReportId, Guid LineId) : ICommand<ExpenseTotalsDto>, ITransactionalRequest;
