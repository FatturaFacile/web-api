// <copyright file="DeleteWorkCenterCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.ProductionMasterData.WorkCenters;

/// <summary>Deletes a work center without sub work centers or routing operations.</summary>
/// <param name="Id">The work center.</param>
public sealed record DeleteWorkCenterCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;
