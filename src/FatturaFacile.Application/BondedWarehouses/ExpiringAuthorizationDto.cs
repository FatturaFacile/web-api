// <copyright file="ExpiringAuthorizationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BondedWarehouses;

/// <summary>
/// An active authorization that expires within 60 days.
/// </summary>
/// <param name="AuthorizationId">The authorization.</param>
/// <param name="AuthorizationCode">Its code.</param>
/// <param name="ValidTo">The last day of validity.</param>
public sealed record ExpiringAuthorizationDto(Guid AuthorizationId, string AuthorizationCode, DateOnly ValidTo);
