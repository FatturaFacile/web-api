// <copyright file="ListWorkSitesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Mobile.Workforce;

/// <summary>
/// Lists the active work sites of the company by name (Laravel "MobileWorkforceController@workSites").
/// </summary>
public sealed record ListWorkSitesQuery : IQuery<IReadOnlyList<WorkSiteDto>>;
