// <copyright file="DeleteExpenseReportCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Expenses;

/// <summary>Deletes a draft expense report.</summary>
/// <param name="Id">The report.</param>
public sealed record DeleteExpenseReportCommand(Guid Id) : ICommand<Unit>;
