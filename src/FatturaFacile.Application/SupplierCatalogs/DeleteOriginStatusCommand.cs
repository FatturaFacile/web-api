// <copyright file="DeleteOriginStatusCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>Deletes a declared origin.</summary>
/// <param name="Id">The id.</param>
public sealed record DeleteOriginStatusCommand(Guid Id) : IRequest<bool>, ITransactionalRequest;
