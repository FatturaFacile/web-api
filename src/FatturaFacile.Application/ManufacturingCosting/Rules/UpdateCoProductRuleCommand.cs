// <copyright file="UpdateCoProductRuleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ManufacturingCosting.Rules;

/// <summary>Changes an allocation rule.</summary>
public sealed record UpdateCoProductRuleCommand : CoProductRuleFields, ICommand<CoProductRuleDto>, ITransactionalRequest
{
    /// <summary>Gets the rule.</summary>
    public Guid Id { get; init; }
}
