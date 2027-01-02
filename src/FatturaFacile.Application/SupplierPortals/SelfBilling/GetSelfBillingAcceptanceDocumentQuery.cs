// <copyright file="GetSelfBillingAcceptanceDocumentQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Rfqs;
using MediatR;

namespace FatturaFacile.Application.SupplierPortals.SelfBilling;

/// <summary>The signed agreement.</summary>
/// <param name="Id">The id.</param>
public sealed record GetSelfBillingAcceptanceDocumentQuery(Guid Id) : IRequest<RfqFile>;
