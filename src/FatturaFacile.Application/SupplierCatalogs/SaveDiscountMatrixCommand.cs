// <copyright file="SaveDiscountMatrixCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>Creates (no identifier) or changes a discount rule.</summary>
/// <param name="Id">The id.</param>
/// <param name="Input">The input.</param>
public sealed record SaveDiscountMatrixCommand(Guid? Id, DiscountMatrixInput Input) : IRequest<DiscountMatrixDto>, ITransactionalRequest;
