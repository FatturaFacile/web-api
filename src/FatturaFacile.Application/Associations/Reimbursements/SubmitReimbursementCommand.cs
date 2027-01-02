// <copyright file="SubmitReimbursementCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Reimbursements;

/// <summary>Submits an expense, or a journey whose amount is distance times the unit price given.</summary>
public sealed record SubmitReimbursementCommand : IRequest<ReimbursementDto>
{
    /// <summary>Gets the person.</summary>
    public Guid? MemberId { get; init; }

    /// <summary>Gets the volunteer record.</summary>
    public Guid? VolunteerId { get; init; }

    /// <summary>Gets the kind.</summary>
    public string? Kind { get; init; }

    /// <summary>Gets the day of the expense.</summary>
    public DateOnly? IncurredOn { get; init; }

    /// <summary>Gets the description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the vehicle.</summary>
    public string? Vehicle { get; init; }

    /// <summary>Gets the plate.</summary>
    public string? Plate { get; init; }

    /// <summary>Gets the distance.</summary>
    public decimal? DistanceKm { get; init; }

    /// <summary>Gets the price of a kilometre.</summary>
    public decimal? UnitPrice { get; init; }

    /// <summary>Gets the amount of an expense.</summary>
    public decimal? Amount { get; init; }

    /// <summary>Gets the project.</summary>
    public Guid? ProjectId { get; init; }

    /// <summary>Gets the campaign.</summary>
    public Guid? CampaignId { get; init; }

    /// <summary>Gets the cost centre.</summary>
    public Guid? CostCenterId { get; init; }

    /// <summary>Gets the expense account.</summary>
    public Guid? ExpenseAccountId { get; init; }
}
