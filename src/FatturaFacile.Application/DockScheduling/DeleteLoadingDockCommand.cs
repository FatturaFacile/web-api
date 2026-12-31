// <copyright file="DeleteLoadingDockCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.DockScheduling;

/// <summary>The request to delete loading dock.</summary>
/// <param name="Id">The id.</param>
public sealed record DeleteLoadingDockCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;
