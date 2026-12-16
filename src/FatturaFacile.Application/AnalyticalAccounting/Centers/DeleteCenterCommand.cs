// <copyright file="DeleteCenterCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AnalyticalAccounting.Centers;

/// <summary>Deletes a center that has no children and that nothing references.</summary>
/// <param name="Id">The center.</param>
public sealed record DeleteCenterCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;
