// <copyright file="ProjectBillingPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.ProjectManagement.Billing;
using FluentValidation;

namespace FatturaFacile.Api.ProjectManagement;

/// <summary>Reads the bodies of the billing contract, SAL certificate, time and materials and retention routes.</summary>
public static class ProjectBillingPayload
{
    /// <summary>Reads a billing contract.</summary>
    /// <param name="id">The project.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpsertBillingContractCommand> ContractAsync(Guid id, JsonElement body, IValidator<UpsertBillingContractCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpsertBillingContractCommand
        {
            ProjectId = id,
            BillingModel = reader.ReadString(body, "billing_model"),
            FiscalJurisdiction = reader.ReadString(body, "fiscal_jurisdiction"),
            CurrencyCode = reader.ReadString(body, "currency_code"),
            ContractTotalValue = reader.ReadDecimal(body, "contract_total_value"),
            AdvancePaymentPercent = reader.ReadDecimal(body, "advance_payment_percent"),
            AdvancePaymentAmount = reader.ReadDecimal(body, "advance_payment_amount"),
            RetentionGuaranteePercent = reader.ReadDecimal(body, "retention_guarantee_percent"),
            RetentionReleaseRule = reader.ReadString(body, "retention_release_rule"),
            RetentionReleaseDate = reader.ReadDateOnly(body, "retention_release_date"),
            CapAmount = reader.ReadDecimal(body, "cap_amount"),
            MarkupPercent = reader.ReadDecimal(body, "markup_percent"),
            RateCardId = reader.ReadGuid(body, "rate_card_id"),
            PrepaidHoursAllowance = reader.ReadDecimal(body, "prepaid_hours_allowance"),
            PrepaidAmountAllowance = reader.ReadDecimal(body, "prepaid_amount_allowance"),
            LowBalanceAlertThresholdPercent = reader.ReadDecimal(body, "low_balance_alert_threshold_percent"),
            Cig = reader.ReadString(body, "cig"),
            Cup = reader.ReadString(body, "cup"),
            ContractReference = reader.ReadString(body, "contract_reference"),
            ContractDate = reader.ReadDateOnly(body, "contract_date"),
            ExpectedVersion = reader.ReadInt(body, "expected_version"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a status move of the billing contract.</summary>
    /// <param name="id">The project.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ChangeBillingStatusCommand> StatusAsync(Guid id, JsonElement body, IValidator<ChangeBillingStatusCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ChangeBillingStatusCommand
        {
            ProjectId = id,
            BillingStatus = reader.ReadString(body, "billing_status"),
            ExpectedVersion = reader.ReadInt(body, "expected_version"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the invoicing of the time and materials of a project.</summary>
    /// <param name="id">The project.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<DraftTimeAndMaterialsCommand> TimeAndMaterialsAsync(Guid id, JsonElement body, IValidator<DraftTimeAndMaterialsCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new DraftTimeAndMaterialsCommand
        {
            ProjectId = id,
            TaxRate = reader.ReadDecimal(body, "tax_rate"),
            UpToDate = reader.ReadDateOnly(body, "up_to_date"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the invoicing of a milestone.</summary>
    /// <param name="id">The project.</param>
    /// <param name="milestoneId">The milestone.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<BillMilestoneCommand> MilestoneAsync(Guid id, Guid milestoneId, JsonElement body, IValidator<BillMilestoneCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new BillMilestoneCommand { ProjectId = id, MilestoneId = milestoneId, TaxRate = reader.ReadDecimal(body, "tax_rate") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the invoicing of a milestone of a project without billing contract.</summary>
    /// <param name="id">The project.</param>
    /// <param name="milestoneId">The milestone.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<BillProjectMilestoneCommand> ProjectMilestoneAsync(Guid id, Guid milestoneId, JsonElement body, IValidator<BillProjectMilestoneCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new BillProjectMilestoneCommand { ProjectId = id, MilestoneId = milestoneId, TaxRate = reader.ReadDecimal(body, "tax_rate") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the invoicing of the time and materials of a project without billing contract.</summary>
    /// <param name="id">The project.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<BillProjectTimeAndMaterialsCommand> ProjectTimeAndMaterialsAsync(Guid id, JsonElement body, IValidator<BillProjectTimeAndMaterialsCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new BillProjectTimeAndMaterialsCommand { ProjectId = id, TaxRate = reader.ReadDecimal(body, "tax_rate"), UpToDate = reader.ReadDateOnly(body, "up_to_date") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a SAL certificate to draft.</summary>
    /// <param name="id">The project.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateSalCertificateCommand> SalAsync(Guid id, JsonElement body, IValidator<CreateSalCertificateCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateSalCertificateCommand
        {
            ProjectId = id,
            PeriodStartDate = reader.ReadDateOnly(body, "period_start_date"),
            PeriodEndDate = reader.ReadDateOnly(body, "period_end_date"),
            CumulativeCompletionPercent = reader.ReadDecimal(body, "cumulative_completion_percent"),
            Notes = reader.ReadString(body, "notes"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the approval of a SAL certificate.</summary>
    /// <param name="id">The project.</param>
    /// <param name="salId">The certificate.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ApproveSalCommand> ApproveAsync(Guid id, Guid salId, JsonElement body, IValidator<ApproveSalCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ApproveSalCommand
        {
            ProjectId = id,
            SalId = salId,
            TaxRate = reader.ReadDecimal(body, "tax_rate"),
            ApprovedBy = reader.ReadString(body, "approved_by"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the cancellation of a SAL certificate.</summary>
    /// <param name="id">The project.</param>
    /// <param name="salId">The certificate.</param>
    /// <param name="body">The optional body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CancelSalCommand> CancelAsync(Guid id, Guid salId, JsonElement? body, IValidator<CancelSalCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CancelSalCommand
        {
            ProjectId = id,
            SalId = salId,
            Reason = body is { } sent ? reader.ReadString(sent, "reason") : default,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the release of the guarantee retention.</summary>
    /// <param name="id">The project.</param>
    /// <param name="body">The optional body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ReleaseRetentionCommand> ReleaseAsync(Guid id, JsonElement? body, IValidator<ReleaseRetentionCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = body is { } sent
            ? new ReleaseRetentionCommand
            {
                ProjectId = id,
                Amount = reader.ReadDecimal(sent, "amount"),
                ReleaseDate = reader.ReadDateOnly(sent, "release_date"),
                AcceptanceConfirmed = reader.ReadBoolean(sent, "acceptance_confirmed"),
                MilestoneId = reader.ReadGuid(sent, "milestone_id"),
                Reason = reader.ReadString(sent, "reason"),
            }
            : new ReleaseRetentionCommand { ProjectId = id };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }
}
