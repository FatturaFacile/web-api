// <copyright file="TenantAccessRequestUserDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Platform.Admin;

/// <summary>
/// The requester of an access request.
/// </summary>
/// <param name="Id">The user identifier.</param>
/// <param name="Name">The display name.</param>
/// <param name="Email">The e-mail address.</param>
/// <param name="EmailVerifiedAt">When the e-mail address was verified.</param>
public sealed record TenantAccessRequestUserDto(Guid Id, string Name, string Email, DateTime? EmailVerifiedAt);
