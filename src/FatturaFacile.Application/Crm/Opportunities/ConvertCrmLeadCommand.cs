// <copyright file="ConvertCrmLeadCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Opportunities;

/// <summary>Converts a lead into a contact, an account and optionally a deal.</summary>
public sealed record ConvertCrmLeadCommand : ICommand<CrmConversionDto>, ITransactionalRequest
{
    /// <summary>Gets the id.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the existing contact id.</summary>
    public Guid? ExistingContactId { get; init; }

    /// <summary>Gets the existing account id.</summary>
    public Guid? ExistingAccountId { get; init; }

    /// <summary>Gets the new account name.</summary>
    public string? NewAccountName { get; init; }

    /// <summary>Gets the account tier.</summary>
    public string? AccountTier { get; init; }

    /// <summary>Gets the contact role.</summary>
    public string? ContactRole { get; init; }

    /// <summary>Gets a value indicating whether the record has the "create opportunity" flag.</summary>
    public bool? CreateOpportunity { get; init; }

    /// <summary>Gets the opportunity name.</summary>
    public string? OpportunityName { get; init; }

    /// <summary>Gets the opportunity amount.</summary>
    public decimal? OpportunityAmount { get; init; }

    /// <summary>Gets the expected close date.</summary>
    public DateOnly? ExpectedCloseDate { get; init; }

    /// <summary>Gets the owner user id.</summary>
    public Guid? OwnerUserId { get; init; }
}
