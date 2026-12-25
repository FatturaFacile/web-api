// <copyright file="SaveVatActivityCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.MultiBranch;

/// <summary>Creates a separate VAT activity, or changes one; a field that is not sent keeps its value.</summary>
public sealed record SaveVatActivityCommand : ICommand<VatActivityDto>, ITransactionalRequest
{
    /// <summary>Gets the activity to change; empty to create one.</summary>
    public Guid? Id { get; init; }

    /// <summary>Gets the code.</summary>
    public Optional<string?> ActivityCode { get; init; }

    /// <summary>Gets the ATECO code.</summary>
    public Optional<string?> AtecoCode { get; init; }

    /// <summary>Gets the description.</summary>
    public Optional<string?> Description { get; init; }

    /// <summary>Gets the regime.</summary>
    public Optional<string?> RegimeType { get; init; }

    /// <summary>Gets the pro-rata percentage.</summary>
    public Optional<decimal?> ProRataDeductionPct { get; init; }

    /// <summary>Gets whether this is the main activity.</summary>
    public Optional<bool?> IsMainActivity { get; init; }

    /// <summary>Gets whether the activity is active.</summary>
    public Optional<bool?> IsActive { get; init; }
}
