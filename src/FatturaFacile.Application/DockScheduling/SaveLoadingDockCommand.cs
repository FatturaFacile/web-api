// <copyright file="SaveLoadingDockCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DockScheduling;

/// <summary>The request to save loading dock.</summary>
/// <param name="Id">The id.</param>
/// <param name="Input">The input.</param>
public sealed record SaveLoadingDockCommand(Guid? Id, LoadingDockInput Input) : ICommand<LoadingDockDto>, ITransactionalRequest;
