// <copyright file="UpdatePflWbsNodeCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.PortfolioPlans;

/// <summary>Changes a WBS node.</summary>
public sealed record UpdatePflWbsNodeCommand : PflWbsNodeFields, ICommand<PflWbsNodeDto>, ITransactionalRequest
{
    /// <summary>Gets the node.</summary>
    public Guid NodeId { get; init; }
}
