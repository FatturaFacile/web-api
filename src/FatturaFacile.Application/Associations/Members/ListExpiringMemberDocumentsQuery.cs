// <copyright file="ListExpiringMemberDocumentsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Associations.Members;

/// <summary>Lists the documents expired or expiring within some days.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Days">The days ahead, 30 by default.</param>
public sealed record ListExpiringMemberDocumentsQuery(GridRequest Grid, int? Days) : IRequest<GridResult<MemberDocumentDto>>;
