// <copyright file="ContractObligationFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ContractRegister.Obligations;

/// <summary>
/// The fields an obligation or milestone is added or changed with (Laravel "SaveContractObligationRequest"). The kind, the title and
/// the due day are required on both; on a change the other fields that are not sent keep their value.
/// </summary>
public abstract record ContractObligationFields
{
    /// <summary>Gets the kind of item: obligation or milestone.</summary>
    public Optional<string?> Type { get; init; }

    /// <summary>Gets the title.</summary>
    public Optional<string?> Title { get; init; }

    /// <summary>Gets the description.</summary>
    public Optional<string?> Description { get; init; }

    /// <summary>Gets who is in charge: own or counterparty.</summary>
    public Optional<string?> ResponsibleParty { get; init; }

    /// <summary>Gets the user in charge, who must be a member of the company.</summary>
    public Optional<Guid?> OwnerUserId { get; init; }

    /// <summary>Gets the due day.</summary>
    public Optional<DateOnly?> DueDate { get; init; }

    /// <summary>Gets the amount of a milestone; it needs a currency.</summary>
    public Optional<decimal?> Amount { get; init; }

    /// <summary>Gets the currency of the amount; it needs an amount.</summary>
    public Optional<string?> Currency { get; init; }

    /// <summary>Gets the number of days before the due day the reminder is raised.</summary>
    public Optional<int?> RemindDaysBefore { get; init; }
}
