// <copyright file="SaveMemberCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Members;

/// <summary>Registers a person or updates one.</summary>
/// <param name="Id">The person, null when registering.</param>
/// <param name="Fields">The values.</param>
public sealed record SaveMemberCommand(Guid? Id, MemberFields Fields) : IRequest<MemberDto>;
