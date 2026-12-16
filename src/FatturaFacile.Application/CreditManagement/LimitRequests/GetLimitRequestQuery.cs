// <copyright file="GetLimitRequestQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CreditManagement.LimitRequests;

/// <summary>Gets a credit limit request.</summary>
/// <param name="Id">The request.</param>
public sealed record GetLimitRequestQuery(Guid Id) : IQuery<LimitRequestDto>;
