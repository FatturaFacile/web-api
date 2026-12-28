// <copyright file="DeleteLotCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Removes a lot.</summary>
/// <param name="LotId">The lot.</param>
public sealed record DeleteLotCommand(Guid LotId) : ICommand<bool>, ITransactionalRequest;
