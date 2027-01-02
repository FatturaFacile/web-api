// <copyright file="ListCrmSegmentMembersQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Segments;

/// <summary>Previews the current members of a segment.</summary>
/// <param name="Id">The segment.</param>
/// <param name="Page">The page, from one.</param>
/// <param name="PerPage">The page size.</param>
public sealed record ListCrmSegmentMembersQuery(Guid Id, int Page, int PerPage) : IQuery<GridPagedResult<CrmSegmentMemberDto>>;
