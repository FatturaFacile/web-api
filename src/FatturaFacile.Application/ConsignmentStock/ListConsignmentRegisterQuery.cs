// <copyright file="ListConsignmentRegisterQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.ConsignmentStock;

/// <summary>
/// Lists the register.
/// </summary>
/// <param name="AgreementId">Agreement filter.</param>
/// <param name="PartnerId">Partner filter.</param>
/// <param name="MovementType">Movement filter.</param>
/// <param name="IntrastatSection">INTRA section filter.</param>
/// <param name="From">First day.</param>
/// <param name="To">Last day.</param>
/// <param name="Page">The page, from 1.</param>
/// <param name="PerPage">The page size.</param>
public sealed record ListConsignmentRegisterQuery(
    Guid? AgreementId,
    Guid? PartnerId,
    string? MovementType,
    string? IntrastatSection,
    DateOnly? From,
    DateOnly? To,
    int Page,
    int PerPage)
    : IRequest<GridPagedResult<ConsignmentRegisterEntryDto>>;
