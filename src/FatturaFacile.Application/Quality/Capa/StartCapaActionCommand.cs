// <copyright file="StartCapaActionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Quality.Nonconformities;

namespace FatturaFacile.Application.Quality.Capa;

/// <summary>Marks an open action as in progress.</summary>
/// <param name="Id">The action.</param>
public sealed record StartCapaActionCommand(Guid Id) : ICommand<CapaActionDto>, ITransactionalRequest;
