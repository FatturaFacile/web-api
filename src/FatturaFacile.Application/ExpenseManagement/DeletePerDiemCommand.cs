// <copyright file="DeletePerDiemCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Removes a per-diem allowance from a draft or rejected expense report.</summary>
/// <param name="ReportId">The report.</param>
/// <param name="PerDiemId">The allowance.</param>
public sealed record DeletePerDiemCommand(Guid ReportId, Guid PerDiemId) : ICommand<Unit>, ITransactionalRequest;
