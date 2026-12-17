// <copyright file="CancelCapaActionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Quality.Nonconformities;

namespace FatturaFacile.Application.Quality.Capa;

/// <summary>Cancels an action that is no longer needed.</summary>
/// <param name="Id">The action.</param>
public sealed record CancelCapaActionCommand(Guid Id) : ICommand<CapaActionDto>, ITransactionalRequest;
