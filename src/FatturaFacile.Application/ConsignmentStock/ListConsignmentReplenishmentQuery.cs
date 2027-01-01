// <copyright file="ListConsignmentReplenishmentQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.ConsignmentStock;

/// <summary>
/// The Min-Max restock suggestions.
/// </summary>
/// <param name="AgreementId">Agreement filter.</param>
public sealed record ListConsignmentReplenishmentQuery(
    Guid? AgreementId)
    : IRequest<IReadOnlyList<ConsignmentReplenishmentDto>>;
