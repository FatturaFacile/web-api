// <copyright file="DossierDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DebtCollection.Dossiers;

/// <summary>A Swiss enforcement dossier.</summary>
public sealed record DossierDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the number.</summary>
    public string Number { get; init; } = string.Empty;

    /// <summary>Gets the debtor.</summary>
    public Guid CustomerId { get; init; }

    /// <summary>Gets the name of the debtor; <see langword="null"/> when the customer no longer exists.</summary>
    public string? CustomerName { get; init; }

    /// <summary>Gets the currency.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the claim.</summary>
    public decimal Principal { get; init; }

    /// <summary>Gets the default interest.</summary>
    public decimal Interest { get; init; }

    /// <summary>Gets the dunning costs.</summary>
    public decimal Fee { get; init; }

    /// <summary>Gets the total claimed.</summary>
    public decimal Total { get; init; }

    /// <summary>Gets the status: generated or submitted.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the enforcement office the request is for.</summary>
    public DossierOfficeSnapshot? Office { get; init; }

    /// <summary>Gets the open items of the claim.</summary>
    public IReadOnlyList<Guid> ReceivableItemIds { get; init; } = [];

    /// <summary>Gets the language of the request.</summary>
    public string Locale { get; init; } = string.Empty;

    /// <summary>Gets when the dossier was generated.</summary>
    public DateTime? GeneratedAt { get; init; }

    /// <summary>Gets when the dossier was submitted.</summary>
    public DateTime? SubmittedAt { get; init; }

    /// <summary>Gets the reference the submission channel gave to the request.</summary>
    public string? SubmissionReference { get; init; }

    /// <summary>Gets a value indicating whether the bundle can be downloaded; it is assembled on demand, so always.</summary>
    public bool HasBundle { get; } = true;
}
