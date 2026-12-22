// <copyright file="GetMemberCardPdfQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.MemberArea;

/// <summary>
/// Renders a member's current digital membership card as PDF.
/// </summary>
/// <param name="AreaToken">The X-Area-Token header value.</param>
/// <param name="MemberId">The member identifier.</param>
public sealed record GetMemberCardPdfQuery(string? AreaToken, Guid MemberId) : IRequest<MemberCardPdfDto>;
