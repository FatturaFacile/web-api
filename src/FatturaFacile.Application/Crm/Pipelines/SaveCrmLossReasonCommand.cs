// <copyright file="SaveCrmLossReasonCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Pipelines;

/// <summary>Creates or updates a loss reason.</summary>
public sealed record SaveCrmLossReasonCommand : ICommand<CrmLossReasonDto>, ITransactionalRequest
{
    /// <summary>Gets the id.</summary>
    public Guid? Id { get; init; }

    /// <summary>Gets the code.</summary>
    public Optional<string?> Code { get; init; }

    /// <summary>Gets the name.</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the translations.</summary>
    public Optional<Dictionary<string, string?>?> Translations { get; init; }

    /// <summary>Gets the requires competitor.</summary>
    public Optional<bool?> RequiresCompetitor { get; init; }

    /// <summary>Gets the sequence.</summary>
    public Optional<int?> Sequence { get; init; }

    /// <summary>Gets the is active.</summary>
    public Optional<bool?> IsActive { get; init; }
}
