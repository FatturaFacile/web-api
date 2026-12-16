// <copyright file="IInsuranceCoverBody.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CreditManagement.Insurance;

/// <summary>The fields of an insurance cover.</summary>
public interface IInsuranceCoverBody
{
    /// <summary>Gets the customer; only a new cover takes one.</summary>
    public Optional<Guid?> CustomerId { get; }

    /// <summary>Gets the amount of receivables insured on the customer.</summary>
    public Optional<decimal?> InsuredLimit { get; }

    /// <summary>Gets the status.</summary>
    public Optional<string?> Status { get; }

    /// <summary>Gets the day the cover was granted.</summary>
    public Optional<DateOnly?> GrantedOn { get; }

    /// <summary>Gets the last day of the cover.</summary>
    public Optional<DateOnly?> ExpiresOn { get; }

    /// <summary>Gets the notes.</summary>
    public Optional<string?> Notes { get; }
}
