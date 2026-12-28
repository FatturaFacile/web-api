// <copyright file="ApproveRunCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>Approves a simulated run and raises the intercompany invoices.</summary>
/// <param name="Id">The run.</param>
public sealed record ApproveRunCommand(Guid Id) : ICommand<RunDetailDto>, ITransactionalRequest;
