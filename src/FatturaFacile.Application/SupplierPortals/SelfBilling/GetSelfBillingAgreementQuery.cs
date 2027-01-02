// <copyright file="GetSelfBillingAgreementQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals.SelfBilling;

/// <summary>One agreement.</summary>
/// <param name="Id">The id.</param>
public sealed record GetSelfBillingAgreementQuery(Guid Id) : IRequest<SelfBillingAgreementDto>;
