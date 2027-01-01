// <copyright file="ImportMetelDiscountsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>Imports a METEL discount file into the discount matrices.</summary>
/// <param name="Input">The input.</param>
public sealed record ImportMetelDiscountsCommand(CatalogImportInput Input) : IRequest<CatalogImportDto>, ITransactionalRequest;
