// <copyright file="DossierContent.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TransferPricing;

/// <summary>The content of a dossier.</summary>
/// <param name="ItCountryFile">The Italian country file.</param>
/// <param name="ChEstvDossier">The Swiss dossier.</param>
/// <param name="Evidence">The evidence.</param>
public sealed record DossierContent(DossierItalianFile ItCountryFile, DossierSwissFile ChEstvDossier, DossierEvidence Evidence);
