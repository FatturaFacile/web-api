// <copyright file="CrmDealsExpiredDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Partners;

/// <summary>The outcome of expiring registrations.</summary>
/// <param name="Expired">The registrations expired.</param>
public sealed record CrmDealsExpiredDto(int Expired);
