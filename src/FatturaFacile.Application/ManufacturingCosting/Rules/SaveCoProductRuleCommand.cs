// <copyright file="SaveCoProductRuleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ManufacturingCosting.Rules;

/// <summary>Creates the rule of an output of a bill of materials, or replaces it.</summary>
public sealed record SaveCoProductRuleCommand : CoProductRuleFields, ICommand<CoProductRuleDto>, ITransactionalRequest
{
    /// <summary>Gets the bill of materials.</summary>
    public Optional<Guid?> BomId { get; init; }

    /// <summary>Gets the output item.</summary>
    public Optional<Guid?> ProductItemId { get; init; }
}
