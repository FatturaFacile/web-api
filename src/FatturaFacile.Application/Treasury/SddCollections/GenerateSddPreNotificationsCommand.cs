// <copyright file="GenerateSddPreNotificationsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.SddCollections;

/// <summary>Gives the notices still missing for a collection date.</summary>
public sealed record GenerateSddPreNotificationsCommand : ICommand<SddNoticeRunDto>, ITransactionalRequest
{
    /// <summary>Gets the collection date.</summary>
    public Optional<DateOnly?> CollectionDate { get; init; }

    /// <summary>Gets CORE or B2B.</summary>
    public Optional<string?> Scheme { get; init; }

    /// <summary>Gets the channel (email by default).</summary>
    public Optional<string?> Channel { get; init; }
}
