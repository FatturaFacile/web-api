// <copyright file="RecalculateRunCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>Rebuilds an editable run from the ledger, keeping the manual overrides.</summary>
/// <param name="Id">The run.</param>
public sealed record RecalculateRunCommand(Guid Id) : ICommand<RunDetailDto>, ITransactionalRequest;
