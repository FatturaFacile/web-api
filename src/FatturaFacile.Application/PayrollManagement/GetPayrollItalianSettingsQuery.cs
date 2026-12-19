// <copyright file="GetPayrollItalianSettingsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Gets the Italian payroll settings of the company; the defaults when it has not stored any.</summary>
public sealed record GetPayrollItalianSettingsQuery : IQuery<PayrollItalianSettingsDto>;
