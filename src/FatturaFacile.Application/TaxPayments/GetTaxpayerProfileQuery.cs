// <copyright file="GetTaxpayerProfileQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Gets the fiscal profile of the company.</summary>
public sealed record GetTaxpayerProfileQuery : IRequest<TaxpayerProfileDto>;
