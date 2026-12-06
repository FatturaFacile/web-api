// <copyright file="UpdateSupplierTermCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Changes a cash-discount agreement ("PUT .../supplier-terms/{id}").
/// </summary>
/// <param name="Id">The agreement.</param>
/// <param name="Input">The body of the request.</param>
public sealed record UpdateSupplierTermCommand(Guid Id, SupplierTermInput Input) : ICommand<SupplierTermDto>, ITransactionalRequest;
