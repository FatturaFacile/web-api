// <copyright file="GetOwnSelfBillingAgreementQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals.SelfBilling;

/// <summary>One agreement of the signed-in supplier.</summary>
/// <param name="Token">The token.</param>
/// <param name="Id">The id.</param>
public sealed record GetOwnSelfBillingAgreementQuery(string? Token, Guid Id) : IRequest<PortalSelfBillingAgreementDto>;
