// <copyright file="GetConsignmentAgreementQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.ConsignmentStock;

/// <summary>
/// Reads an agreement.
/// </summary>
/// <param name="AgreementId">The agreement.</param>
public sealed record GetConsignmentAgreementQuery(
    Guid AgreementId)
    : IRequest<ConsignmentAgreementDto>;
