// <copyright file="StartCatalogImportCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>Imports a price list file.</summary>
/// <param name="Input">The input.</param>
public sealed record StartCatalogImportCommand(CatalogImportInput Input) : IRequest<CatalogImportDto>, ITransactionalRequest;
