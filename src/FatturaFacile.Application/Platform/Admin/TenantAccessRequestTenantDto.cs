// <copyright file="TenantAccessRequestTenantDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Platform.Admin;

/// <summary>
/// The company of a decided access request.
/// </summary>
/// <param name="Id">The company identifier.</param>
/// <param name="Name">The company name.</param>
public sealed record TenantAccessRequestTenantDto(Guid Id, string Name);
