// <copyright file="GetPayslipBatchQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.HumanResources.Payslips;

/// <summary>Reads a payslip batch with its documents.</summary>
/// <param name="Id">The batch.</param>
public sealed record GetPayslipBatchQuery(Guid Id) : IRequest<PayslipBatchDto>;
