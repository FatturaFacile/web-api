// <copyright file="ListConsignmentAgreementsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.ConsignmentStock;

/// <summary>
/// Lists the agreements.
/// </summary>
/// <param name="Direction">Direction filter.</param>
/// <param name="Status">Status filter.</param>
/// <param name="PartnerId">Partner filter.</param>
/// <param name="Page">The page, from 1.</param>
/// <param name="PerPage">The page size.</param>
public sealed record ListConsignmentAgreementsQuery(
    string? Direction,
    string? Status,
    Guid? PartnerId,
    int Page,
    int PerPage)
    : IRequest<GridPagedResult<ConsignmentAgreementDto>>;
