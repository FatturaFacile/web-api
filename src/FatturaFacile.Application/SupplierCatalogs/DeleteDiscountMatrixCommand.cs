// <copyright file="DeleteDiscountMatrixCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>Deletes a discount rule.</summary>
/// <param name="Id">The id.</param>
public sealed record DeleteDiscountMatrixCommand(Guid Id) : IRequest<bool>, ITransactionalRequest;
