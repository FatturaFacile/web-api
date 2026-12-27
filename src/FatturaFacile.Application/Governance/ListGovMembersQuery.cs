// <copyright file="ListGovMembersQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Governance;

/// <summary>Lists the active members of the company.</summary>
public sealed record ListGovMembersQuery : IRequest<IReadOnlyList<GovMemberDto>>;
