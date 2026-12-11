// <copyright file="CloseSupplierReturnCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Returns.SupplierReturns;

/// <summary>
/// Closes a shipped or credited return ("POST /api/v1/returns/supplier-returns/{id}/close").
/// </summary>
/// <param name="Id">The return.</param>
public sealed record CloseSupplierReturnCommand(Guid Id) : ICommand<SupplierReturnDto>, ITransactionalRequest;
