// <copyright file="UsTaxNexus.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// A sales tax nexus of the tenant in a US state (table "us_tax_nexus", Laravel "UsTaxNexus"): the connection with the state that
/// obliges the tenant to collect its sales tax, with the registration number and the economic thresholds.
/// </summary>
public sealed class UsTaxNexus : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The maximum length of the registration number.
    /// </summary>
    public const int RegistrationNumberMaxLength = 60;

    /// <summary>
    /// Initializes a new instance of the <see cref="UsTaxNexus"/> class.
    /// </summary>
    /// <param name="state">The two letter state code.</param>
    /// <param name="nexusType">The nexus type (see <see cref="UsTaxVocabulary.NexusTypes"/>).</param>
    /// <param name="establishedOn">The day the nexus started.</param>
    /// <exception cref="ArgumentException">The state or the type is not valid.</exception>
    public UsTaxNexus(string state, string nexusType, DateOnly establishedOn)
    {
        State = UsTaxVocabulary.NormalizeState(state);
        Revise(nexusType, establishedOn, endedOn: null, registrationNumber: null, salesThreshold: null, transactionsThreshold: null);
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the two letter state code, upper case; it never changes.
    /// </summary>
    public string State { get; }

    /// <summary>
    /// Gets the nexus type.
    /// </summary>
    public string NexusType { get; private set; } = string.Empty;

    /// <summary>
    /// Gets the day the nexus started.
    /// </summary>
    public DateOnly EstablishedOn { get; private set; }

    /// <summary>
    /// Gets the day the nexus ended; <see langword="null"/> while it lasts.
    /// </summary>
    public DateOnly? EndedOn { get; private set; }

    /// <summary>
    /// Gets the sales tax registration number in the state.
    /// </summary>
    public string? RegistrationNumber { get; private set; }

    /// <summary>
    /// Gets the economic threshold on the sales amount.
    /// </summary>
    public decimal? SalesThreshold { get; private set; }

    /// <summary>
    /// Gets the economic threshold on the number of transactions.
    /// </summary>
    public int? TransactionsThreshold { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Replaces the changeable attributes of the nexus.
    /// </summary>
    /// <param name="nexusType">The nexus type.</param>
    /// <param name="establishedOn">The day the nexus started.</param>
    /// <param name="endedOn">The day the nexus ended, or <see langword="null"/>.</param>
    /// <param name="registrationNumber">The registration number.</param>
    /// <param name="salesThreshold">The sales threshold.</param>
    /// <param name="transactionsThreshold">The transactions threshold.</param>
    /// <exception cref="ArgumentException">The type is not valid.</exception>
    /// <exception cref="ArgumentOutOfRangeException">A threshold is negative or the nexus ends before it starts.</exception>
    public void Revise(string nexusType, DateOnly establishedOn, DateOnly? endedOn, string? registrationNumber, decimal? salesThreshold, int? transactionsThreshold)
    {
        if (!UsTaxVocabulary.IsNexusType(nexusType))
        {
            throw new ArgumentException("The nexus type is not supported.", nameof(nexusType));
        }

        if (endedOn is { } end && end < establishedOn)
        {
            throw new ArgumentOutOfRangeException(nameof(endedOn), endedOn, "The nexus cannot end before it starts.");
        }

        if (salesThreshold < 0m)
        {
            throw new ArgumentOutOfRangeException(nameof(salesThreshold), salesThreshold, "The threshold cannot be negative.");
        }

        if (transactionsThreshold < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(transactionsThreshold), transactionsThreshold, "The threshold cannot be negative.");
        }

        NexusType = nexusType;
        EstablishedOn = establishedOn;
        EndedOn = endedOn;
        RegistrationNumber = CatalogText.Optional(registrationNumber, RegistrationNumberMaxLength, nameof(registrationNumber));
        SalesThreshold = salesThreshold;
        TransactionsThreshold = transactionsThreshold;
    }

    /// <summary>
    /// Determines whether the nexus is in force on a day.
    /// </summary>
    /// <param name="day">The day.</param>
    /// <returns><see langword="true"/> when the day is inside the period of the nexus.</returns>
    public bool IsActiveOn(DateOnly day) => EstablishedOn <= day && (EndedOn is null || EndedOn >= day);
}
