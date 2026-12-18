// <copyright file="TransferTimeToPayrollCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.TimeRules;

/// <summary>Transfers the working time of a month to the variable payroll inputs.</summary>
/// <param name="Year">The year.</param>
/// <param name="Month">The month (1 to 12).</param>
public sealed record TransferTimeToPayrollCommand(int Year, int Month) : ICommand<PayrollTransferDto>, ITransactionalRequest;
