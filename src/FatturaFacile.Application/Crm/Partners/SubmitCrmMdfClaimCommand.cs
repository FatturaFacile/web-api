// <copyright file="SubmitCrmMdfClaimCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Partners;

/// <summary>Submits a claim against a fund.</summary>
public sealed record SubmitCrmMdfClaimCommand : ICommand<CrmMdfClaimDto>, ITransactionalRequest
{
    /// <summary>Gets the fund.</summary>
    public Guid FundId { get; init; }

    /// <summary>Gets the activity.</summary>
    public string? Activity { get; init; }

    /// <summary>Gets the amount.</summary>
    public decimal? Amount { get; init; }

    /// <summary>Gets the day of the activity.</summary>
    public DateOnly? ActivityDate { get; init; }
}
