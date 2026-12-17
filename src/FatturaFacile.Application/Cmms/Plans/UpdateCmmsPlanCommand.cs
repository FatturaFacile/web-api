// <copyright file="UpdateCmmsPlanCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Cmms.Plans;

/// <summary>Changes a maintenance plan.</summary>
public sealed record UpdateCmmsPlanCommand : CmmsPlanFields, ICommand<CmmsPlanDto>, ITransactionalRequest
{
    /// <summary>Gets the plan.</summary>
    public Guid Id { get; init; }
}
