// <copyright file="DeleteEtimMappingCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>Deletes an ETIM mapping.</summary>
/// <param name="Id">The id.</param>
public sealed record DeleteEtimMappingCommand(Guid Id) : IRequest<bool>, ITransactionalRequest;
