// <copyright file="MergeCrmContactsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Merges;

/// <summary>Merges a duplicate contact into a surviving one.</summary>
public sealed record MergeCrmContactsCommand : ICommand<CrmContactMergeDto>, ITransactionalRequest
{
    /// <summary>Gets the contact that remains.</summary>
    public Guid? SurvivorId { get; init; }

    /// <summary>Gets the contact given up.</summary>
    public Guid? MergedId { get; init; }

    /// <summary>Gets a value indicating whether empty fields of the survivor are filled; true when absent.</summary>
    public bool? FillMissing { get; init; }
}
