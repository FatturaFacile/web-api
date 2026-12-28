// <copyright file="CreateRunCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>Stores a simulation.</summary>
/// <param name="Input">The period and scope.</param>
public sealed record CreateRunCommand(RunInput Input) : ICommand<RunDetailDto>, ITransactionalRequest;
