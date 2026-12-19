// <copyright file="CareersTenant.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Platform;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>The company behind a careers slug.</summary>
/// <param name="Settings">The careers settings of the company.</param>
/// <param name="Tenant">The company.</param>
public sealed record CareersTenant(RecruitingCareersSettings Settings, Tenant Tenant);
