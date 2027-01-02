// <copyright file="GetSelfBillingRunQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals.SelfBilling;

/// <summary>One run with its lines.</summary>
/// <param name="Id">The id.</param>
public sealed record GetSelfBillingRunQuery(Guid Id) : IRequest<SelfBillingRunDto>;
