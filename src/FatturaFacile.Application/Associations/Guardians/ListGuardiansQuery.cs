// <copyright file="ListGuardiansQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Guardians;

/// <summary>Lists the guardians of a minor.</summary>
/// <param name="MemberId">The person.</param>
public sealed record ListGuardiansQuery(Guid MemberId)
    : IRequest<IReadOnlyList<GuardianshipDto>>;
