// <copyright file="UpdateWorkCenterCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProductionMasterData.WorkCenters;

/// <summary>Changes a work center.</summary>
public sealed record UpdateWorkCenterCommand : WorkCenterFields, ICommand<WorkCenterDto>, ITransactionalRequest
{
    /// <summary>Gets the work center.</summary>
    public Guid Id { get; init; }
}
