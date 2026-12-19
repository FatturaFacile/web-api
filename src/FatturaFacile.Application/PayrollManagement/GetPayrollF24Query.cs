// <copyright file="GetPayrollF24Query.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Builds the F24 payment form of the withholding tax of a month from the final payslips.</summary>
/// <param name="Year">The year.</param>
/// <param name="Month">The month.</param>
public sealed record GetPayrollF24Query(int? Year, int? Month) : IQuery<PayrollFilingDto>, IPayrollMonthRequest;
