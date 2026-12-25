// <copyright file="DeleteBenchmarkCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>Deletes an own benchmark study.</summary>
/// <param name="Id">The study.</param>
public sealed record DeleteBenchmarkCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;
