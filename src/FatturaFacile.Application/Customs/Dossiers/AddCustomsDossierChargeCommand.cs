// <copyright file="AddCustomsDossierChargeCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Customs.Dossiers;

/// <summary>Adds a cost or a revenue to a dossier, in the currency of the dossier.</summary>
public sealed record AddCustomsDossierChargeCommand : ICommand<CustomsDossierChargeDto>, ITransactionalRequest
{
    /// <summary>Gets the dossier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets "cost" or "revenue".</summary>
    public Optional<string?> Kind { get; init; }

    /// <summary>Gets the category.</summary>
    public Optional<string?> Category { get; init; }

    /// <summary>Gets a value indicating whether a cost is direct.</summary>
    public Optional<bool?> IsDirect { get; init; }

    /// <summary>Gets the description.</summary>
    public Optional<string?> Description { get; init; }

    /// <summary>Gets the amount.</summary>
    public Optional<decimal?> Amount { get; init; }

    /// <summary>Gets the VAT rate.</summary>
    public Optional<decimal?> TaxRate { get; init; }

    /// <summary>Gets the supplier.</summary>
    public Optional<Guid?> SupplierContactId { get; init; }
}
