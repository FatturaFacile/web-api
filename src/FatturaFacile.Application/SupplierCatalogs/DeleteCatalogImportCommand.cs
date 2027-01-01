// <copyright file="DeleteCatalogImportCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>Deletes an import run; the articles stay.</summary>
/// <param name="Id">The id.</param>
public sealed record DeleteCatalogImportCommand(Guid Id) : IRequest<bool>, ITransactionalRequest;
