// <copyright file="CreateChainCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DownPayments.Common;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DownPayments.Chains;

/// <summary>
/// Opens a chain from a sales order, quote or contract and runs the installment plan wizard (Laravel "DownPaymentChainController::store").
/// </summary>
/// <param name="Plan">The source and the plan.</param>
public sealed record CreateChainCommand(ChainPlanSpec Plan) : ICommand<ChainDetailDto>, ITransactionalRequest
{
    /// <summary>The longest note.</summary>
    public const int NotesMaxLength = 2000;

    /// <summary>Gets the notes.</summary>
    public Optional<string?> Notes { get; init; }
}
