// <copyright file="SaveCrmDiscountThresholdCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Cpq;

/// <summary>Creates or changes a threshold; absent fields stay as they are.</summary>
public sealed record SaveCrmDiscountThresholdCommand : ICommand<CrmDiscountThresholdDto>
{
    /// <summary>Gets the threshold, or null to create one.</summary>
    public Guid? Id { get; init; }

    /// <summary>Gets the total discount from which the approval is needed.</summary>
    public decimal? FromDiscountPercent { get; init; }

    /// <summary>Gets the approving role.</summary>
    public string? ApproverRole { get; init; }
}
