// <copyright file="SaveCrmPipelineCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Pipelines;

/// <summary>Creates or updates a pipeline.</summary>
public sealed record SaveCrmPipelineCommand : ICommand<CrmPipelineDto>, ITransactionalRequest
{
    /// <summary>Gets the id.</summary>
    public Guid? Id { get; init; }

    /// <summary>Gets the code.</summary>
    public Optional<string?> Code { get; init; }

    /// <summary>Gets the name.</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the business line.</summary>
    public Optional<string?> BusinessLine { get; init; }

    /// <summary>Gets the market.</summary>
    public Optional<string?> Market { get; init; }

    /// <summary>Gets the currency.</summary>
    public Optional<string?> Currency { get; init; }

    /// <summary>Gets the translations.</summary>
    public Optional<Dictionary<string, string?>?> Translations { get; init; }

    /// <summary>Gets the sequence.</summary>
    public Optional<int?> Sequence { get; init; }

    /// <summary>Gets the is default.</summary>
    public Optional<bool?> IsDefault { get; init; }

    /// <summary>Gets the is active.</summary>
    public Optional<bool?> IsActive { get; init; }

    /// <summary>Gets the install standard stages.</summary>
    public Optional<bool?> InstallStandardStages { get; init; }
}
