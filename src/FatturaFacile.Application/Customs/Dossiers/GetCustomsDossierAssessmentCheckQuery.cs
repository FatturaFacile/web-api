// <copyright file="GetCustomsDossierAssessmentCheckQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Customs.Dossiers;

/// <summary>Compares the duty and VAT billed on a dossier with those assessed.</summary>
/// <param name="Id">The dossier.</param>
public sealed record GetCustomsDossierAssessmentCheckQuery(Guid Id) : IRequest<CustomsBillingCheckDto>;
