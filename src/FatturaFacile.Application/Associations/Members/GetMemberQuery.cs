// <copyright file="GetMemberQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Members;

/// <summary>Shows a person with the history per year.</summary>
/// <param name="Id">The person.</param>
public sealed record GetMemberQuery(Guid Id) : IRequest<MemberDto>;
