// <copyright file="NotifyConsignmentDeadlinesCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ConsignmentStock;

/// <summary>
/// Sends the deadline alerts of the company and returns the agreements whose expired lots must be invoiced.
/// </summary>
public sealed record NotifyConsignmentDeadlinesCommand : ICommand<IReadOnlyList<Guid>>, ITransactionalRequest;
