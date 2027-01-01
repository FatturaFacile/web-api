// <copyright file="SaveOriginDocumentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>Creates (no identifier) or changes a proof of origin.</summary>
/// <param name="Id">The id.</param>
/// <param name="Input">The input.</param>
public sealed record SaveOriginDocumentCommand(Guid? Id, OriginDocumentInput Input) : IRequest<OriginDocumentDto>, ITransactionalRequest;
