// <copyright file="DownloadMembershipCardQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.MemberArea;
using MediatR;

namespace FatturaFacile.Application.Associations.Memberships;

/// <summary>Renders the card of a membership.</summary>
/// <param name="Id">The membership.</param>
public sealed record DownloadMembershipCardQuery(Guid Id)
    : IRequest<MemberCardPdfDto>;
