// <copyright file="ExportMunicipalCompensationQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Exports the data of the cantonal financial compensation as a CSV file; the layout belongs to this application and is not an official file.</summary>
/// <param name="Filter">The year and the regime filter.</param>
public sealed record ExportMunicipalCompensationQuery(FrontierFilter Filter) : IQuery<FrontierCompensationFile>, IFrontierFiltered;
