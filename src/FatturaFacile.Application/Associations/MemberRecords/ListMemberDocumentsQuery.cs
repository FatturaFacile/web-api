// <copyright file="ListMemberDocumentsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.MemberRecords;

/// <summary>Lists the documents shared with a member.</summary>
/// <param name="AreaToken">The X-Area-Token header.</param>
/// <param name="MemberId">The member.</param>
public sealed record ListMemberDocumentsQuery(string? AreaToken, Guid MemberId) : IRequest<IReadOnlyList<AreaDocumentDto>>;
