// <copyright file="SaveLineCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Adds a line to a draft or rejected expense report, or replaces one of its lines.</summary>
/// <param name="ReportId">The report.</param>
/// <param name="LineId">The line to replace; null adds a line.</param>
/// <param name="Input">The fields of the line.</param>
public sealed record SaveLineCommand(Guid ReportId, Guid? LineId, ExpenseLineInput Input) : ICommand<ExpenseClaimLineDto>, ITransactionalRequest;
