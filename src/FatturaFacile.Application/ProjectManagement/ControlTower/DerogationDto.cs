// <copyright file="DerogationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.ProjectManagement;

namespace FatturaFacile.Application.ProjectManagement.ControlTower;

/// <summary>A request to exceed the budget of a WBS node with a purchase order.</summary>
public sealed record DerogationDto
{
    /// <summary>Gets the derogation.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the project.</summary>
    public Guid ProjectId { get; init; }

    /// <summary>Gets the WBS node.</summary>
    public Guid WbsNodeId { get; init; }

    /// <summary>Gets the purchase order.</summary>
    public Guid PurchaseOrderId { get; init; }

    /// <summary>Gets the cost category.</summary>
    public string CostCategory { get; init; } = string.Empty;

    /// <summary>Gets the amount of the order.</summary>
    [FixedScaleDecimal(4)]
    public decimal RequestedAmount { get; init; }

    /// <summary>Gets the authorized budget.</summary>
    [FixedScaleDecimal(4)]
    public decimal AuthorizedBudget { get; init; }

    /// <summary>Gets the exposure before the order.</summary>
    [FixedScaleDecimal(4)]
    public decimal CurrentExposure { get; init; }

    /// <summary>Gets the amount over the tolerance limit.</summary>
    [FixedScaleDecimal(4)]
    public decimal OverrunAmount { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets who decided.</summary>
    public Guid? DecidedBy { get; init; }

    /// <summary>Gets when it was decided.</summary>
    public DateTime? DecidedAt { get; init; }

    /// <summary>Gets the notes of the decision.</summary>
    public string? DecisionNotes { get; init; }

    /// <summary>Gets the change order it was converted to.</summary>
    public Guid? ChangeOrderId { get; init; }

    /// <summary>Gets when the request was made.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Builds the answer of a derogation.</summary>
    /// <param name="derogation">The derogation.</param>
    /// <returns>The answer.</returns>
    public static DerogationDto From(PrjPoBudgetDerogation derogation)
    {
        ArgumentNullException.ThrowIfNull(derogation);
        return new DerogationDto
        {
            Id = derogation.Id,
            ProjectId = derogation.ProjectId,
            WbsNodeId = derogation.WbsNodeId,
            PurchaseOrderId = derogation.PurchaseOrderId,
            CostCategory = derogation.CostCategory,
            RequestedAmount = derogation.RequestedAmount,
            AuthorizedBudget = derogation.AuthorizedBudget,
            CurrentExposure = derogation.CurrentExposure,
            OverrunAmount = derogation.OverrunAmount,
            Status = derogation.Status,
            DecidedBy = derogation.DecidedBy,
            DecidedAt = derogation.DecidedAt,
            DecisionNotes = derogation.DecisionNotes,
            ChangeOrderId = derogation.ChangeOrderId,
            CreatedAt = derogation.CreatedAt,
        };
    }
}
