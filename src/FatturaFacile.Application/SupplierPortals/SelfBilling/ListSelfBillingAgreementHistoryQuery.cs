// <copyright file="ListSelfBillingAgreementHistoryQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals.SelfBilling;

/// <summary>The history of an agreement.</summary>
/// <param name="Id">The id.</param>
public sealed record ListSelfBillingAgreementHistoryQuery(Guid Id) : IRequest<IReadOnlyList<SelfBillingEventDto>>;
