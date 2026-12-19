// <copyright file="GetUniEmensQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Builds the data of the monthly social security declaration (UniEmens) from the final payslips.</summary>
/// <param name="Year">The year.</param>
/// <param name="Month">The month.</param>
public sealed record GetUniEmensQuery(int? Year, int? Month) : IQuery<PayrollFilingDto>, IPayrollMonthRequest;
