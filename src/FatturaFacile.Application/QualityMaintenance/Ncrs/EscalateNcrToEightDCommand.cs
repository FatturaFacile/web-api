// <copyright file="EscalateNcrToEightDCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.QualityMaintenance.EightD;

namespace FatturaFacile.Application.QualityMaintenance.Ncrs;

/// <summary>Opens the 8D report of a non-conformity; an active one that already covers it is returned instead.</summary>
public sealed record EscalateNcrToEightDCommand : EightDHeaderFields, ICommand<EightDDto>, ITransactionalRequest
{
    /// <summary>Gets the non-conformity.</summary>
    public Guid Id { get; init; }
}
