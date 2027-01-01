// <copyright file="SaveOriginStatusCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>Creates (no identifier) or changes a declared origin.</summary>
/// <param name="Id">The id.</param>
/// <param name="Input">The input.</param>
public sealed record SaveOriginStatusCommand(Guid? Id, OriginStatusInput Input) : IRequest<OriginStatusDto>, ITransactionalRequest;
