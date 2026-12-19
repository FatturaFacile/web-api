// <copyright file="GetPayrollAgreementQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Reads a collective agreement with its levels.</summary>
/// <param name="Id">The agreement.</param>
public sealed record GetPayrollAgreementQuery(Guid Id) : IQuery<PayrollCollectiveAgreementDto>;
