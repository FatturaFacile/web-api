// <copyright file="SaveSelfBillingAgreementCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals.SelfBilling;

/// <summary>Creates an agreement, or replaces a draft.</summary>
/// <param name="Id">The id.</param>
/// <param name="Input">The input.</param>
public sealed record SaveSelfBillingAgreementCommand(Guid? Id, SelfBillingAgreementInput Input) : IRequest<SelfBillingAgreementDto>;
