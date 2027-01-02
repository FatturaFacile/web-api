// <copyright file="ListSelfBillingRunHistoryQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals.SelfBilling;

/// <summary>The history of a run.</summary>
/// <param name="Id">The id.</param>
public sealed record ListSelfBillingRunHistoryQuery(Guid Id) : IRequest<IReadOnlyList<SelfBillingEventDto>>;
