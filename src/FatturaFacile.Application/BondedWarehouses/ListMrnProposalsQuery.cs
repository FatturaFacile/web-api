// <copyright file="ListMrnProposalsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.BondedWarehouses;

/// <summary>
/// A page of MRN lot proposals, newest first.
/// </summary>
/// <param name="Status">Status filter.</param>
/// <param name="Mrn">MRN filter.</param>
/// <param name="Page">The page, from 1.</param>
/// <param name="PerPage">The page size.</param>
public sealed record ListMrnProposalsQuery(string? Status, string? Mrn, int Page, int PerPage) : IRequest<GridPagedResult<MrnLotProposalDto>>;
