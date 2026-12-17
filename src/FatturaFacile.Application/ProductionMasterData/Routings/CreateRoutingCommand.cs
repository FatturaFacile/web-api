// <copyright file="CreateRoutingCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProductionMasterData.Routings;

/// <summary>Creates an active routing with its operations.</summary>
public sealed record CreateRoutingCommand : RoutingFields, ICommand<RoutingDto>, ITransactionalRequest;
