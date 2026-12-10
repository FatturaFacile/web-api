// <copyright file="ListMobileTenantsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Platform.Admin;

namespace FatturaFacile.Application.Mobile.Tenants;

/// <summary>
/// Lists the companies the signed-in user belongs to, for the company switcher of the app (Laravel "MobileTenantController").
/// </summary>
public sealed record ListMobileTenantsQuery : IQuery<IReadOnlyList<UserTenantAccessDto>>;
