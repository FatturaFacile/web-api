// <copyright file="GetPayrollCertificateQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Gets a salary certificate.</summary>
/// <param name="Id">The certificate.</param>
public sealed record GetPayrollCertificateQuery(Guid Id) : IQuery<PayrollSalaryCertificateDto>;
