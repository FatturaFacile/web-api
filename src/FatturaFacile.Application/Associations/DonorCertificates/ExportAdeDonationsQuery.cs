// <copyright file="ExportAdeDonationsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.DonorCertificates;

/// <summary>Builds the annual communication of the liberal donations to the Agenzia delle Entrate.</summary>
/// <param name="Year">The year.</param>
public sealed record ExportAdeDonationsQuery(int Year) : IRequest<AdeDonationsFileDto>;
