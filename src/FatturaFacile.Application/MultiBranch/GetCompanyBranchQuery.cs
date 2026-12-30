// <copyright file="GetCompanyBranchQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.MultiBranch;

/// <summary>Gets a branch.</summary>
/// <param name="Id">The branch.</param>
public sealed record GetCompanyBranchQuery(Guid Id) : IQuery<CompanyBranchDto>;
