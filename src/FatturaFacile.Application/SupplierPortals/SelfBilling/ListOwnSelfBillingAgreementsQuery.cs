// <copyright file="ListOwnSelfBillingAgreementsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals.SelfBilling;

/// <summary>The agreements of the signed-in supplier.</summary>
/// <param name="Token">The token.</param>
public sealed record ListOwnSelfBillingAgreementsQuery(string? Token) : IRequest<IReadOnlyList<PortalSelfBillingAgreementDto>>;
