// <copyright file="AcceptOwnSelfBillingAgreementCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals.SelfBilling;

/// <summary>The supplier accepts the procedure electronically.</summary>
/// <param name="Token">The token.</param>
/// <param name="Id">The id.</param>
/// <param name="Accepted">The accepted.</param>
/// <param name="Client">The client.</param>
public sealed record AcceptOwnSelfBillingAgreementCommand(string? Token, Guid Id, bool? Accepted, SupplierPortalClient Client) : IRequest<PortalSelfBillingAgreementDto>;
