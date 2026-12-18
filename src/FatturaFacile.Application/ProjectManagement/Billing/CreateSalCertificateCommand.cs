// <copyright file="CreateSalCertificateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Billing;

/// <summary>Drafts the next SAL progress certificate of a project.</summary>
public sealed record CreateSalCertificateCommand : ICommand<SalCertificateDto>, ITransactionalRequest
{
    /// <summary>Gets the project.</summary>
    public Guid ProjectId { get; init; }

    /// <summary>Gets the start of the period.</summary>
    public Optional<DateOnly?> PeriodStartDate { get; init; }

    /// <summary>Gets the end of the period.</summary>
    public Optional<DateOnly?> PeriodEndDate { get; init; }

    /// <summary>Gets the cumulative completion, above 0 and up to 100.</summary>
    public Optional<decimal?> CumulativeCompletionPercent { get; init; }

    /// <summary>Gets the notes.</summary>
    public Optional<string?> Notes { get; init; }
}
