// <copyright file="GetMemberCardQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.MemberArea;

/// <summary>
/// Retrieves the current membership card and QR payload for a member.
/// </summary>
/// <param name="AreaToken">The X-Area-Token header value.</param>
/// <param name="MemberId">The member identifier.</param>
public sealed record GetMemberCardQuery(string? AreaToken, Guid MemberId) : IRequest<MemberCardDto>;
