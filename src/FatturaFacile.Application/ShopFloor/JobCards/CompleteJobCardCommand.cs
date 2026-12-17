// <copyright file="CompleteJobCardCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ShopFloor.JobCards;

/// <summary>Completes a job card, which confirms the operation.</summary>
public sealed record CompleteJobCardCommand : ICommand<JobCardDto>, ITransactionalRequest
{
    /// <summary>Gets the job card.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the good units.</summary>
    public Optional<decimal?> GoodUnits { get; init; }

    /// <summary>Gets the scrapped units.</summary>
    public Optional<decimal?> ScrapUnits { get; init; }

    /// <summary>Gets the scrap reason.</summary>
    public Optional<string?> ScrapReason { get; init; }

    /// <summary>Gets the setup minutes.</summary>
    public Optional<decimal?> SetupMinutes { get; init; }

    /// <summary>Gets the labour minutes.</summary>
    public Optional<decimal?> LaborMinutes { get; init; }

    /// <summary>Gets whether the operation is completed.</summary>
    public Optional<bool?> IsFinal { get; init; }

    /// <summary>Gets the posting date.</summary>
    public Optional<DateOnly?> PostingDate { get; init; }
}
