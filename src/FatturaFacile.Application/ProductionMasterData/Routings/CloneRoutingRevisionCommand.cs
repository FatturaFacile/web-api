// <copyright file="CloneRoutingRevisionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProductionMasterData.Routings;

/// <summary>Copies a routing into its next revision, as a draft.</summary>
/// <param name="Id">The routing.</param>
/// <param name="Revision">The new label, the next one when null.</param>
public sealed record CloneRoutingRevisionCommand(Guid Id, string? Revision) : ICommand<RoutingDto>, ITransactionalRequest;
