// <copyright file="SaveCrmAccountCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Accounts;

/// <summary>Creates or updates an account.</summary>
public sealed record SaveCrmAccountCommand : ICommand<CrmAccountDto>, ITransactionalRequest
{
    /// <summary>Gets the id.</summary>
    public Guid? Id { get; init; }

    /// <summary>Gets the name.</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the contact id.</summary>
    public Optional<Guid?> ContactId { get; init; }

    /// <summary>Gets the tier.</summary>
    public Optional<string?> Tier { get; init; }

    /// <summary>Gets the industry.</summary>
    public Optional<string?> Industry { get; init; }

    /// <summary>Gets the website.</summary>
    public Optional<string?> Website { get; init; }

    /// <summary>Gets the status.</summary>
    public Optional<string?> Status { get; init; }

    /// <summary>Gets the annual revenue.</summary>
    public Optional<decimal?> AnnualRevenue { get; init; }

    /// <summary>Gets the employee count.</summary>
    public Optional<int?> EmployeeCount { get; init; }

    /// <summary>Gets the tags.</summary>
    public Optional<List<string>?> Tags { get; init; }

    /// <summary>Gets the owner user id.</summary>
    public Optional<Guid?> OwnerUserId { get; init; }

    /// <summary>Gets the parent account id.</summary>
    public Optional<Guid?> ParentAccountId { get; init; }

    /// <summary>Gets the vat number.</summary>
    public Optional<string?> VatNumber { get; init; }

    /// <summary>Gets the fiscal code.</summary>
    public Optional<string?> FiscalCode { get; init; }

    /// <summary>Gets the email.</summary>
    public Optional<string?> Email { get; init; }

    /// <summary>Gets the phone.</summary>
    public Optional<string?> Phone { get; init; }

    /// <summary>Gets the pec.</summary>
    public Optional<string?> Pec { get; init; }

    /// <summary>Gets the sdi code.</summary>
    public Optional<string?> SdiCode { get; init; }

    /// <summary>Gets the country.</summary>
    public Optional<string?> Country { get; init; }
}
