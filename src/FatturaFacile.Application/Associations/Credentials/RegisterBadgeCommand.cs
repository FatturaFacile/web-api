// <copyright file="RegisterBadgeCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Credentials;

/// <summary>Registers a badge for a person.</summary>
/// <param name="MemberId">The person.</param>
/// <param name="Uid">The badge identifier.</param>
/// <param name="ExpiresAt">When it stops working.</param>
public sealed record RegisterBadgeCommand(Guid MemberId, string? Uid, DateTimeOffset? ExpiresAt)
    : IRequest<CredentialDto>;
