// <copyright file="DeleteSelfBillingAgreementCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals.SelfBilling;

/// <summary>Removes a draft agreement without runs.</summary>
/// <param name="Id">The id.</param>
public sealed record DeleteSelfBillingAgreementCommand(Guid Id) : IRequest<Unit>;
