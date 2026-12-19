// <copyright file="DeleteReportCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Deletes a draft expense report with its lines and allowances.</summary>
/// <param name="Id">The report.</param>
public sealed record DeleteReportCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;
