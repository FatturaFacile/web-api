// <copyright file="OpenPayslipLinkQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Opens a delivered payslip with the token of its link and the birth date of the employee.</summary>
/// <param name="Token">The token of the link.</param>
/// <param name="BirthDate">The birth date of the employee.</param>
public sealed record OpenPayslipLinkQuery(string? Token, DateOnly? BirthDate) : IQuery<PayrollPayslipDto>;
