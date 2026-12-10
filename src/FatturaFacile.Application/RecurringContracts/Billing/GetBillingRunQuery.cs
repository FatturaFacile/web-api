// <copyright file="GetBillingRunQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.RecurringContracts.Billing;

/// <summary>
/// Gets a billing run with its items, their contracts, customers and invoices.
/// </summary>
/// <param name="Id">The run.</param>
public sealed record GetBillingRunQuery(Guid Id) : IQuery<BillingRunDto>;
