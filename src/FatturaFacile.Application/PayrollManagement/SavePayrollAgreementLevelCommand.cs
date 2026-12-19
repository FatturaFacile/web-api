// <copyright file="SavePayrollAgreementLevelCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Adds a level to a collective agreement, or changes one when the level identifier is given.</summary>
public sealed record SavePayrollAgreementLevelCommand : ICommand<PayrollCollectiveAgreementLevelDto>, ITransactionalRequest
{
    /// <summary>Gets the longest level code.</summary>
    public const int MaximumLevelLength = 30;

    /// <summary>Gets the longest description.</summary>
    public const int MaximumDescriptionLength = 255;

    /// <summary>Gets the agreement.</summary>
    public Guid AgreementId { get; init; }

    /// <summary>Gets the level to change, none to add one.</summary>
    public Guid? LevelId { get; init; }

    /// <summary>Gets the level code.</summary>
    public Optional<string?> Level { get; init; }

    /// <summary>Gets the description.</summary>
    public Optional<string?> Description { get; init; }

    /// <summary>Gets the monthly minimum wage.</summary>
    public Optional<decimal?> MonthlyMinimum { get; init; }
}
