// <copyright file="ListMemberAuthorizationsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.MemberArea;

/// <summary>
/// Lists authorizations for a minor ward as their guardian.
/// </summary>
/// <param name="AreaToken">The X-Area-Token header value.</param>
/// <param name="MemberId">The minor member identifier.</param>
public sealed record ListMemberAuthorizationsQuery(string? AreaToken, Guid MemberId)
    : IRequest<IReadOnlyList<AreaAuthorizationDto>>;
