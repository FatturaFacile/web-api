// <copyright file="DeleteSnapshotCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>Deletes a snapshot.</summary>
/// <param name="Id">The snapshot.</param>
public sealed record DeleteSnapshotCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;
