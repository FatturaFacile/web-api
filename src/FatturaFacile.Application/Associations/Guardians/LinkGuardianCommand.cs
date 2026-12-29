// <copyright file="LinkGuardianCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Guardians;

/// <summary>Links a guardian to a minor.</summary>
/// <param name="MemberId">The minor.</param>
/// <param name="Fields">The values.</param>
public sealed record LinkGuardianCommand(Guid MemberId, GuardianFields Fields)
    : IRequest<GuardianshipDto>;
