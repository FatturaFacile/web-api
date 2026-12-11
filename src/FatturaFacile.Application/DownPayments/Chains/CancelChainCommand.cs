// <copyright file="CancelChainCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DownPayments.Common;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DownPayments.Chains;

/// <summary>
/// Cancels a chain that has issued nothing yet.
/// </summary>
/// <param name="ChainId">The chain.</param>
public sealed record CancelChainCommand(Guid ChainId) : ICommand<ChainDetailDto>, ITransactionalRequest;
