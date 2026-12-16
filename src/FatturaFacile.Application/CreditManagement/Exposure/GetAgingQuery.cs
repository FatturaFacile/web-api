// <copyright file="GetAgingQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CreditManagement.Exposure;

/// <summary>Gets the ageing of the open receivables today.</summary>
/// <param name="CustomerId">The customer to keep, as sent; every customer when empty.</param>
public sealed record GetAgingQuery(string? CustomerId) : IQuery<CreditAgingDto>;
