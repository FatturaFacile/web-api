// <copyright file="GetGroupCompanyQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CorporateGroup;

/// <summary>Reads a company with its sites and accounts.</summary>
/// <param name="Id">The company.</param>
public sealed record GetGroupCompanyQuery(Guid Id) : IQuery<CompanyDetailDto>;
