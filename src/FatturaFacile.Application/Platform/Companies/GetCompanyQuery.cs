// <copyright file="GetCompanyQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Platform.Companies;

/// <summary>
/// Reads a company of the active tenant.
/// </summary>
/// <param name="Id">The company identifier.</param>
public sealed record GetCompanyQuery(Guid Id) : IQuery<CompanyDto>;
