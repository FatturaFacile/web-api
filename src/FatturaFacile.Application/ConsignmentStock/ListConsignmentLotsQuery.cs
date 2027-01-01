// <copyright file="ListConsignmentLotsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.ConsignmentStock;

/// <summary>
/// Lists the lot positions.
/// </summary>
/// <param name="AgreementId">Agreement filter.</param>
/// <param name="ProductId">Product filter.</param>
/// <param name="Status">Status filter.</param>
/// <param name="Direction">Direction filter.</param>
/// <param name="TrafficLight">Traffic light filter.</param>
/// <param name="Page">The page, from 1.</param>
/// <param name="PerPage">The page size.</param>
public sealed record ListConsignmentLotsQuery(
    Guid? AgreementId,
    Guid? ProductId,
    string? Status,
    string? Direction,
    string? TrafficLight,
    int Page,
    int PerPage)
    : IRequest<GridPagedResult<ConsignmentLotDto>>;
