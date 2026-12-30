// <copyright file="ReverseRunCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>Reverses a run, crediting its invoices.</summary>
/// <param name="Id">The run.</param>
/// <param name="Reason">Why.</param>
public sealed record ReverseRunCommand(Guid Id, string? Reason) : ICommand<RunDetailDto>, ITransactionalRequest;
