// <copyright file="ListSelfBillingSourcesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals.SelfBilling;

/// <summary>The unbilled sources of the active agreements of a supplier, or of one agreement.</summary>
/// <param name="AgreementId">The agreement id.</param>
/// <param name="SupplierId">The supplier id.</param>
/// <param name="From">The from.</param>
/// <param name="To">The to.</param>
public sealed record ListSelfBillingSourcesQuery(Guid? AgreementId, Guid? SupplierId, DateOnly? From, DateOnly? To) : IRequest<IReadOnlyList<SelfBillingSourceGroupDto>>;
