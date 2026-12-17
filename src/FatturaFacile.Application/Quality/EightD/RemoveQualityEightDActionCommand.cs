// <copyright file="RemoveQualityEightDActionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Quality.EightD;

/// <summary>Removes a task and cancels its CAPA action.</summary>
/// <param name="Id">The investigation.</param>
/// <param name="ActionId">The task.</param>
public sealed record RemoveQualityEightDActionCommand(Guid Id, Guid ActionId) : ICommand<QualityEightDDto>, ITransactionalRequest;
