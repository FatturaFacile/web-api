// <copyright file="SbcCustomerDossierSummaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.BoundedContext.Dossiers;

/// <summary>
/// The customer 360 summary: the dossier with its subsidiaries and its commercial pipeline.
/// </summary>
/// <param name="Dossier">The dossier, with its subsidiaries.</param>
/// <param name="Pipeline">The commercial pipeline of the dossier.</param>
public sealed record SbcCustomerDossierSummaryDto(SbcCustomerDossierDto Dossier, SbcDossierPipelineDto Pipeline);
