// <copyright file="AssignSocialRoleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Members;

/// <summary>Gives an office to a person for a period.</summary>
/// <param name="MemberId">The person.</param>
/// <param name="Fields">The values.</param>
public sealed record AssignSocialRoleCommand(Guid MemberId, SocialRoleAssignmentFields Fields)
    : IRequest<MemberSocialRoleDto>;
