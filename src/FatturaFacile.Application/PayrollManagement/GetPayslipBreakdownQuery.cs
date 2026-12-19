// <copyright file="GetPayslipBreakdownQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Gets the cross-border breakdown of a payslip: Swiss gross, social deductions, theoretical 100 % withholding tax against the one withheld, net pay and the euro conversion.</summary>
/// <param name="EmployeeId">The employee.</param>
/// <param name="PayslipId">The payslip.</param>
/// <param name="Options">The optional exchange rate.</param>
public sealed record GetPayslipBreakdownQuery(Guid EmployeeId, Guid PayslipId, FrontierStatementOptions Options) : IQuery<FrontierBreakdownDto>, IFrontierStatementRequest;
