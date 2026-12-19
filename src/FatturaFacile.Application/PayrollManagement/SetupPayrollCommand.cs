// <copyright file="SetupPayrollCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Creates what the Swiss payroll of the company needs and does not have yet: today its Swiss payroll settings.</summary>
public sealed record SetupPayrollCommand : ICommand<PayrollSetupDto>, ITransactionalRequest;
