// <copyright file="ActOnSelfBillingAgreementCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals.SelfBilling;

/// <summary>A step of the life of an agreement: submit, approve, reject, suspend, resume or terminate.</summary>
/// <param name="Id">The id.</param>
/// <param name="Step">The step.</param>
/// <param name="Reason">The reason.</param>
public sealed record ActOnSelfBillingAgreementCommand(Guid Id, string Step, string? Reason) : IRequest<SelfBillingAgreementDto>;
