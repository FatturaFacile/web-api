// <copyright file="GetRevenueContractQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.SubscriptionBilling.Common;

namespace FatturaFacile.Application.SubscriptionBilling.Revenue;

/// <summary>
/// Gets a revenue contract with its performance obligations and monthly slices.
/// </summary>
/// <param name="RevenueContractId">The revenue contract.</param>
public sealed record GetRevenueContractQuery(Guid RevenueContractId) : IQuery<RevenueContractDto>;
