// <copyright file="MarkItalianPayrollPeriodPaidCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ItalianPayroll;

/// <summary>Marks the salaries of a month as paid.</summary>
/// <param name="PeriodId">The period.</param>
public sealed record MarkItalianPayrollPeriodPaidCommand(Guid PeriodId) : ICommand<ItalianPayrollPeriodDto>, ITransactionalRequest;
