// <copyright file="DossierSettlement.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DebtCollection.Dossiers;

/// <summary>A payment or credit that settled part of a claim.</summary>
/// <param name="Type">The kind of settlement.</param>
/// <param name="Reference">The reference of the source document.</param>
/// <param name="Amount">The amount.</param>
/// <param name="ValueDate">The value date.</param>
public sealed record DossierSettlement(string Type, string? Reference, decimal Amount, DateOnly ValueDate);
