// <copyright file="AssignRegistryTypeCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Members;

/// <summary>Gives a registry type to a person.</summary>
/// <param name="MemberId">The person.</param>
/// <param name="Fields">The values.</param>
public sealed record AssignRegistryTypeCommand(Guid MemberId, RegistryTypeAssignmentFields Fields)
    : IRequest<MemberRegistryAssignmentDto>;
