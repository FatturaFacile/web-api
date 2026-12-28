// <copyright file="GetTaxVstRefundClaimQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Shows a refund claim.</summary>
/// <param name="Id">The claim.</param>
public sealed record GetTaxVstRefundClaimQuery(Guid Id) : IQuery<TaxVstRefundClaimDto>;
