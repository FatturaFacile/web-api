// <copyright file="XbrlTaxonomy.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>The taxonomy of an XBRL instance.</summary>
/// <param name="Prefix">The element prefix.</param>
/// <param name="Namespace">The element namespace.</param>
/// <param name="EntryPoint">The schema of the instance.</param>
/// <param name="Version">The release.</param>
/// <param name="Unit">The currency of the facts.</param>
/// <param name="EntityScheme">The scheme of the entity identifier.</param>
public sealed record XbrlTaxonomy(string Prefix, string Namespace, string EntryPoint, string Version, string Unit, string EntityScheme);
