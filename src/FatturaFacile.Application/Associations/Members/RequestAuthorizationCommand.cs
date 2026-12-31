// <copyright file="RequestAuthorizationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.MemberArea;
using MediatR;

namespace FatturaFacile.Application.Associations.Members;

/// <summary>Asks the guardians of a person for an authorization.</summary>
/// <param name="MemberId">The person.</param>
/// <param name="Title">The title.</param>
/// <param name="Body">The text to accept.</param>
/// <param name="ValidUntil">The last day it holds.</param>
public sealed record RequestAuthorizationCommand(Guid MemberId, string? Title, string? Body, DateOnly? ValidUntil) : IRequest<AreaAuthorizationDto>;
