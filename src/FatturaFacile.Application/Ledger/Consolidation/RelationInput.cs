// <copyright file="RelationInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// An intercompany relation with its account mappings.
/// </summary>
/// <param name="Relation">The relation.</param>
/// <param name="Mappings">The account mappings of the relation.</param>
public sealed record RelationInput(IntercompanyRelation Relation, IReadOnlyList<IntercompanyAccountMapping> Mappings);
