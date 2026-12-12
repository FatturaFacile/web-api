// <copyright file="CancelPickWaveCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Waves;

/// <summary>
/// Cancels a released picking wave and the pick lists of it that are not done.
/// </summary>
/// <param name="Id">The wave.</param>
public sealed record CancelPickWaveCommand(Guid Id) : ICommand<PickWaveDto>, ITransactionalRequest;
