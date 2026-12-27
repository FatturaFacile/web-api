// <copyright file="RevokeUserSessionsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Iam.Roles;

/// <summary>Ends every session of a member.</summary>
/// <param name="UserId">The member.</param>
public sealed record RevokeUserSessionsCommand(Guid UserId) : IRequest<int>;
