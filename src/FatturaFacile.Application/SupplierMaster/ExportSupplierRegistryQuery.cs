// <copyright file="ExportSupplierRegistryQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>Exports the supplier registry for audit.</summary>
/// <param name="Filter">The filter.</param>
/// <param name="Format">csv, xlsx or pdf.</param>
public sealed record ExportSupplierRegistryQuery(RegistryFilter Filter, string Format) : IRequest<ExportFile>;
