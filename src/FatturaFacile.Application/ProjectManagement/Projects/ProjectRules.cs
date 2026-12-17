// <copyright file="ProjectRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.RegularExpressions;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using FluentValidation.Results;

namespace FatturaFacile.Application.ProjectManagement.Projects;

/// <summary>The validation of the master data of a project.</summary>
/// <param name="contacts">The contacts.</param>
/// <param name="costCenters">The cost centers.</param>
/// <param name="projects">The projects.</param>
/// <param name="memberships">The memberships.</param>
/// <param name="tenants">The tenant.</param>
public sealed partial class ProjectRules(
    IRepository<Contact> contacts,
    IRepository<CostCenter> costCenters,
    IRepository<PrjProject> projects,
    IRepository<TenantMembership> memberships,
    ITenantProvider tenants)
{
    private const decimal MaxValue = 999_999_999_999m;

    [GeneratedRegex("^[A-Z0-9]{15}$", RegexOptions.ExplicitCapture, 1000)]
    private static partial Regex CupPattern { get; }

    [GeneratedRegex("^[A-Z0-9]{10}$", RegexOptions.ExplicitCapture, 1000)]
    private static partial Regex CigPattern { get; }

    [GeneratedRegex("^[A-Z]{3}$", RegexOptions.ExplicitCapture, 1000)]
    private static partial Regex CurrencyPattern { get; }

    [GeneratedRegex("^(?!0{7})[01]{7}$", RegexOptions.ExplicitCapture, 1000)]
    private static partial Regex MaskPattern { get; }

    /// <summary>Checks the shape of the fields shared by opening and changing.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="fields">The fields.</param>
    /// <param name="creating">Whether the project is being opened.</param>
    public static void Check(ICollection<ValidationFailure> failures, ProjectFields fields, bool creating)
    {
        ArgumentNullException.ThrowIfNull(fields);
        var required = creating ? Presence.Required : Presence.RequiredWhenSent;
        ContractRules.Text(failures, "name", fields.Name, required, 255);
        ContractRules.Text(failures, "description", fields.Description, Presence.Optional, 5000);
        ContractRules.OneOf(failures, "billing_method", fields.BillingMethod, required, PrjVocabulary.BillingMethods);
        ContractRules.OneOf(failures, "revenue_recognition_method", fields.RevenueRecognitionMethod, Presence.Optional, PrjVocabulary.RecognitionMethods);
        ContractRules.OneOf(failures, "sdi_reference_block", fields.SdiReferenceBlock, Presence.Optional, PrjVocabulary.SdiReferenceBlocks);
        ContractRules.OneOf(failures, "sector_type", fields.SectorType, Presence.Optional, PrjVocabulary.SectorTypes);
        ContractRules.Amount(failures, "contract_value", fields.ContractValue, required, 0m, MaxValue);
        ContractRules.Amount(failures, "target_margin_percent", fields.TargetMarginPercent, Presence.Optional, -100m, 100m);
        _ = ContractRules.Filled(failures, "planned_start_date", fields.PlannedStartDate, required);
        _ = ContractRules.Filled(failures, "planned_end_date", fields.PlannedEndDate, required);
        _ = ContractRules.Filled(failures, "project_manager_user_id", fields.ProjectManagerUserId, required);
        ClmValidation.NotBefore(failures, "planned_end_date", fields.PlannedEndDate.Value, fields.PlannedStartDate.Value, "planned_start_date");
        Format(failures, "cup_code", fields.CupCode, CupPattern);
        Format(failures, "cig_code", fields.CigCode, CigPattern);
        CheckCalendar(failures, fields);
    }

    /// <summary>Checks what only an opening carries.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="command">The command.</param>
    public static void CheckCreation(ICollection<ValidationFailure> failures, CreateProjectCommand command)
    {
        ArgumentNullException.ThrowIfNull(command);
        ContractRules.Text(failures, "project_number", new Optional<string?>(command.ProjectNumber), Presence.Required, 100);
        ContractRules.OneOf(failures, "project_type", new Optional<string?>(command.ProjectType), Presence.Required, PrjVocabulary.ProjectTypes);
        _ = ContractRules.Filled(failures, "contact_id", new Optional<Guid?>(command.ContactId), Presence.Required);
        if (command.Currency is { } currency && !CurrencyPattern.IsMatch(currency))
        {
            ContractRules.Add(failures, "currency", "The currency field must be a three letter code.");
        }

        if (command.PortfolioId is not null)
        {
            Invalid(failures, "portfolio_id");
        }

        CheckPhases(failures, command.Phases);
        CheckMilestones(failures, command.Milestones);
    }

    /// <summary>Checks that the referenced records exist.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="command">The command.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task CheckCreationReferencesAsync(ICollection<ValidationFailure> failures, CreateProjectCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);
        return CheckReferencesAsync(failures, command, cancellationToken);
    }

    /// <summary>Checks that the project manager is a member of the company.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="userId">The user.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public async Task CheckManagerAsync(ICollection<ValidationFailure> failures, Guid? userId, CancellationToken cancellationToken)
    {
        if (userId is not { } user)
        {
            return;
        }

        if (tenants.TenantId is not { } tenantId || !await memberships.AnyAsync(m => m.TenantId == tenantId && m.UserId == user, cancellationToken).ConfigureAwait(false))
        {
            Invalid(failures, "project_manager_user_id");
        }
    }

    private static void Invalid(ICollection<ValidationFailure> failures, string field) =>
        ContractRules.Add(failures, field, $"The selected {ContractRules.Label(field)} is invalid.");

    private static void Format(ICollection<ValidationFailure> failures, string field, Optional<string?> value, Regex pattern)
    {
        if (value.Value is { } text && !pattern.IsMatch(text))
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field format is invalid.");
        }
    }

    private static void CheckCalendar(ICollection<ValidationFailure> failures, ProjectFields fields)
    {
        Format(failures, "working_days_mask", fields.WorkingDaysMask, MaskPattern);
        if (fields.NonWorkingDates.Value is not { } dates)
        {
            return;
        }

        if (dates.Count > 400 || dates.Any(d => !DateOnly.TryParseExact(d, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _)))
        {
            ContractRules.Add(failures, "non_working_dates", "The non working dates must be at most 400 dates in the format Y-m-d.");
        }
    }

    private static void CheckPhases(ICollection<ValidationFailure> failures, IReadOnlyList<PhaseInput> phases)
    {
        if (phases.Count > 100)
        {
            ContractRules.Add(failures, "phases", "The phases field must not have more than 100 items.");
        }

        for (var index = 0; index < phases.Count; index++)
        {
            var phase = phases[index];
            var key = $"phases.{index.ToString(CultureInfo.InvariantCulture)}.";
            ContractRules.Text(failures, key + "name", new Optional<string?>(phase.Name), Presence.Required, 150);
            if (phase.SequenceOrder < 1)
            {
                ContractRules.Add(failures, key + "sequence_order", "The sequence order must be at least 1.");
            }
        }
    }

    private static void CheckMilestones(ICollection<ValidationFailure> failures, IReadOnlyList<MilestoneInput> milestones)
    {
        if (milestones.Count > 200)
        {
            ContractRules.Add(failures, "milestones", "The milestones field must not have more than 200 items.");
        }

        for (var index = 0; index < milestones.Count; index++)
        {
            var milestone = milestones[index];
            var key = $"milestones.{index.ToString(CultureInfo.InvariantCulture)}.";
            ContractRules.Text(failures, key + "name", new Optional<string?>(milestone.Name), Presence.Required, 150);
            _ = ContractRules.Filled(failures, key + "milestone_date", new Optional<DateOnly?>(milestone.MilestoneDate), Presence.Required);
            ContractRules.Amount(failures, key + "billing_amount", new Optional<decimal?>(milestone.BillingAmount), Presence.Optional, 0m, MaxValue);
            ContractRules.Amount(failures, key + "billing_percentage", new Optional<decimal?>(milestone.BillingPercentage), Presence.Optional, 0m, 100m);
        }
    }

    private async Task CheckReferencesAsync(ICollection<ValidationFailure> failures, CreateProjectCommand command, CancellationToken cancellationToken)
    {
        if (command.ContactId is { } contact && !await contacts.AnyAsync(c => c.Id == contact, cancellationToken).ConfigureAwait(false))
        {
            Invalid(failures, "contact_id");
        }

        if (command.CostCenterId is { } costCenter && !await costCenters.AnyAsync(c => c.Id == costCenter, cancellationToken).ConfigureAwait(false))
        {
            Invalid(failures, "cost_center_id");
        }

        if (command.ParentProjectId is { } parent && !await projects.AnyAsync(p => p.Id == parent, cancellationToken).ConfigureAwait(false))
        {
            Invalid(failures, "parent_project_id");
        }

        await CheckManagerAsync(failures, command.ProjectManagerUserId.Value, cancellationToken).ConfigureAwait(false);
    }
}
