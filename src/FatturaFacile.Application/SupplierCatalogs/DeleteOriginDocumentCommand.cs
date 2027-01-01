// <copyright file="DeleteOriginDocumentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>Deletes a proof of origin.</summary>
/// <param name="Id">The id.</param>
public sealed record DeleteOriginDocumentCommand(Guid Id) : IRequest<bool>, ITransactionalRequest;
