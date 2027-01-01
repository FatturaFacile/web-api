// <copyright file="ListConsignmentDeclarationsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.ConsignmentStock;

/// <summary>
/// Lists the consumption declarations.
/// </summary>
/// <param name="AgreementId">Agreement filter.</param>
/// <param name="DeclarationType">Type filter.</param>
/// <param name="Page">The page, from 1.</param>
/// <param name="PerPage">The page size.</param>
public sealed record ListConsignmentDeclarationsQuery(
    Guid? AgreementId,
    string? DeclarationType,
    int Page,
    int PerPage)
    : IRequest<GridPagedResult<ConsignmentDeclarationDto>>;
