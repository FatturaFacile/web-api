// <copyright file="GetMemberFeesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.MemberRecords;

/// <summary>Reads the fees of a member.</summary>
/// <param name="AreaToken">The X-Area-Token header.</param>
/// <param name="MemberId">The member.</param>
public sealed record GetMemberFeesQuery(string? AreaToken, Guid MemberId) : IRequest<AreaFeesDto>;
