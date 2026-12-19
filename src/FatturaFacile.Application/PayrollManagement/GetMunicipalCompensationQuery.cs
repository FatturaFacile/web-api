// <copyright file="GetMunicipalCompensationQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Gets the data of the cantonal financial compensation: workers, days worked in Switzerland, gross pay and withholding tax by municipality of residence.</summary>
/// <param name="Filter">The year and the regime filter.</param>
public sealed record GetMunicipalCompensationQuery(FrontierFilter Filter) : IQuery<FrontierCompensationDto>, IFrontierFiltered;
