// <copyright file="SaveEtimMappingCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>Creates (no identifier) or changes an ETIM mapping.</summary>
/// <param name="Id">The id.</param>
/// <param name="Input">The input.</param>
public sealed record SaveEtimMappingCommand(Guid? Id, EtimMappingInput Input) : IRequest<EtimMappingDto>, ITransactionalRequest;
