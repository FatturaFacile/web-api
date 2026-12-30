// <copyright file="GetStatutoryPackageQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>The deposit package of a dossier with its documents.</summary>
/// <param name="Id">The dossier.</param>
public sealed record GetStatutoryPackageQuery(Guid Id) : IQuery<PackageBundleDto>;
