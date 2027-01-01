// <copyright file="AdvanceDockVisitCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DockScheduling;

/// <summary>The request to advance dock visit.</summary>
/// <param name="Id">The id.</param>
/// <param name="Step">The step.</param>
public sealed record AdvanceDockVisitCommand(Guid Id, DockVisitStep Step) : ICommand<DockYardCardDto>, ITransactionalRequest;
