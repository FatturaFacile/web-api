// <copyright file="ListStaffAuthorizationsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.MemberArea;
using MediatR;

namespace FatturaFacile.Application.Associations.Members;

/// <summary>Lists the authorizations asked for a person.</summary>
/// <param name="MemberId">The person.</param>
public sealed record ListStaffAuthorizationsQuery(Guid MemberId) : IRequest<IReadOnlyList<AreaAuthorizationDto>>;
