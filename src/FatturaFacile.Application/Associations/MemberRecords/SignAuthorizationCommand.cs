// <copyright file="SignAuthorizationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.MemberArea;
using MediatR;

namespace FatturaFacile.Application.Associations.MemberRecords;

/// <summary>Records the acceptance of an authorization by a guardian.</summary>
/// <param name="AreaToken">The X-Area-Token header.</param>
/// <param name="MemberId">The member.</param>
/// <param name="AuthorizationId">The authorization.</param>
/// <param name="SignedName">The typed name.</param>
/// <param name="IpAddress">The client address.</param>
/// <param name="UserAgent">The client.</param>
public sealed record SignAuthorizationCommand(string? AreaToken, Guid MemberId, Guid AuthorizationId, string SignedName, string? IpAddress, string? UserAgent) : IRequest<AreaAuthorizationDto>;
