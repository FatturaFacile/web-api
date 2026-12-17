// <copyright file="ContractNoticeFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Contracts;

/// <summary>The notice period and installment fields shared by the contract commands.</summary>
public abstract record ContractNoticeFields
{
    /// <summary>Gets the notice period.</summary>
    public Optional<int?> NoticePeriodValue { get; init; }

    /// <summary>Gets the notice unit.</summary>
    public Optional<string?> NoticePeriodUnit { get; init; }

    /// <summary>Gets the employer notice period.</summary>
    public Optional<int?> NoticePeriodEmployerValue { get; init; }

    /// <summary>Gets the employer notice unit.</summary>
    public Optional<string?> NoticePeriodEmployerUnit { get; init; }

    /// <summary>Gets the employee notice period.</summary>
    public Optional<int?> NoticePeriodEmployeeValue { get; init; }

    /// <summary>Gets the employee notice unit.</summary>
    public Optional<string?> NoticePeriodEmployeeUnit { get; init; }

    /// <summary>Gets the legal basis of the notice.</summary>
    public Optional<string?> NoticePeriodBasis { get; init; }

    /// <summary>Gets the salary installments per year.</summary>
    public Optional<int?> InstallmentsPerYear { get; init; }

    /// <summary>Gets the job title.</summary>
    public Optional<string?> JobTitle { get; init; }

    /// <summary>Gets the last day.</summary>
    public Optional<DateOnly?> EndDate { get; init; }

    /// <summary>Gets the end of the probation.</summary>
    public Optional<DateOnly?> ProbationEndDate { get; init; }

    /// <summary>Gets the collective agreement name.</summary>
    public Optional<string?> CollectiveAgreement { get; init; }

    /// <summary>Gets the collective agreement reference.</summary>
    public Optional<Guid?> CollectiveAgreementId { get; init; }

    /// <summary>Gets the agreement level reference.</summary>
    public Optional<Guid?> CollectiveAgreementLevelId { get; init; }

    /// <summary>Gets the level code.</summary>
    public Optional<string?> LevelCode { get; init; }

    /// <summary>Gets the free terms.</summary>
    public Optional<JsonElement?> Terms { get; init; }

    /// <summary>Gets the notes.</summary>
    public Optional<string?> Notes { get; init; }
}
