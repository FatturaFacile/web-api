// <copyright file="ClmPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Platform.Access;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Clm;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Clm.Common;

/// <summary>
/// Builds the views of the contracts, their clauses, versions, links, signature workflows and clause templates.
/// </summary>
/// <param name="calendar">The calendar of the active tenant.</param>
/// <param name="users">The user directory.</param>
/// <param name="clauses">The contract clauses.</param>
/// <param name="obligations">The obligations.</param>
/// <param name="versions">The versions.</param>
/// <param name="links">The linked records.</param>
/// <param name="workflows">The signature workflows.</param>
public sealed class ClmPresenter(
    ITenantCalendar calendar,
    IUserDirectory users,
    IRepository<ClmContractClause> clauses,
    IRepository<ClmContractObligation> obligations,
    IRepository<ClmContractVersion> versions,
    IRepository<ClmLinkedRecord> links,
    IRepository<ClmSignatureWorkflow> workflows)
{
    /// <summary>Builds the view of a clause template in a language.</summary>
    /// <param name="template">The template.</param>
    /// <param name="locale">The language ("it", "en", "de" or "fr").</param>
    /// <returns>The view.</returns>
    public static ClmClauseTemplateDto PresentTemplate(ClmClauseTemplate template, string locale)
    {
        ArgumentNullException.ThrowIfNull(template);
        var titles = ClmJson.ParseMap(template.TitleTranslations);
        var bodies = ClmJson.ParseMap(template.BodyTranslations);
        return new ClmClauseTemplateDto(
            template.Id,
            template.TenantId,
            template.TenantId is null,
            template.Code,
            template.Category,
            ClmJson.Localize(titles, template.Title, locale),
            titles,
            ClmJson.Localize(bodies, template.Body, locale),
            bodies,
            template.IsOnerousArt1341,
            template.GoverningLaw,
            template.Version,
            template.IsActive,
            template.SortOrder);
    }

    /// <summary>Builds the view of a contract without its related rows.</summary>
    /// <param name="contract">The contract.</param>
    /// <param name="today">Today, for the days left to the notice deadline.</param>
    /// <returns>The view.</returns>
    public static ClmContractDto PresentBase(ClmContractAgreement contract, DateOnly today)
    {
        ArgumentNullException.ThrowIfNull(contract);
        return new ClmContractDto(
            contract.Id,
            contract.TenantId,
            contract.LegalEntityId,
            contract.ContractNumber,
            contract.Title,
            contract.Description,
            contract.CounterpartyType,
            contract.CounterpartyId,
            contract.CounterpartyName,
            contract.Category,
            contract.EffectiveDate,
            contract.InitialEndDate,
            contract.RenewalType,
            contract.RenewalTermMonths,
            contract.TerminationNoticeDays,
            contract.LastValidCancellationDate,
            ClmCancellationDeadline.DaysRemaining(contract.LastValidCancellationDate, today),
            ClmCancellationDeadline.ClassifyBucket(contract.LastValidCancellationDate, today),
            ContractAmounts.Format4(contract.TotalContractValue),
            ContractAmounts.Format4(contract.ConsumedContractValue),
            ContractAmounts.Format4(contract.RemainingValue),
            contract.BurnDownPercentage,
            contract.Currency,
            contract.IndexationRule,
            contract.IndexationPercentage is { } percentage ? ContractAmounts.Format4(percentage) : null,
            contract.LastIndexedAt,
            contract.NextIndexationDate,
            contract.Status,
            contract.RequiresDoubleSignatureArt1341,
            contract.GoverningLaw,
            contract.OwnerUserId,
            contract.DmsDocumentId,
            contract.SignatureEnvelopeId,
            contract.PrimarySignedAt,
            contract.DoubleSignatureArt1341SignedAt,
            contract.NoticeSentDate,
            contract.NoticeMethod,
            contract.NoticeProtocolReference,
            contract.NoticeAttachmentId,
            contract.NoticeIsLate,
            contract.CurrentVersionNumber,
            contract.CreatedAt,
            contract.UpdatedAt);
    }

    /// <summary>Builds the view of a clause.</summary>
    /// <param name="clause">The clause.</param>
    /// <returns>The view.</returns>
    public static ClmContractClauseDto PresentClause(ClmContractClause clause)
    {
        ArgumentNullException.ThrowIfNull(clause);
        return new ClmContractClauseDto(
            clause.Id,
            clause.ContractId,
            clause.TemplateId,
            clause.ClauseCode,
            clause.Category,
            clause.Title,
            clause.Body,
            clause.IsOnerousArt1341,
            clause.IsCustomOverride,
            clause.ClauseVersion,
            clause.SortOrder,
            clause.Art1341AcknowledgedAt,
            clause.Art1341AcknowledgedBy);
    }

    /// <summary>Builds the view of an obligation.</summary>
    /// <param name="obligation">The obligation.</param>
    /// <returns>The view.</returns>
    public static ClmObligationDto PresentObligation(ClmContractObligation obligation)
    {
        ArgumentNullException.ThrowIfNull(obligation);
        return new ClmObligationDto(
            obligation.Id,
            obligation.ContractId,
            obligation.Title,
            obligation.Description,
            obligation.ObligationType,
            obligation.OwnerUserId,
            obligation.DueDate,
            obligation.RecurrenceRule,
            obligation.Status,
            obligation.CompletedAt,
            obligation.CompletedByUserId,
            obligation.EvidenceDocumentId,
            obligation.CompletionNotes,
            obligation.ParentObligationId);
    }

    /// <summary>Builds the view of a version.</summary>
    /// <param name="version">The version.</param>
    /// <returns>The view.</returns>
    public static ClmVersionDto PresentVersion(ClmContractVersion version)
    {
        ArgumentNullException.ThrowIfNull(version);
        return new ClmVersionDto(
            version.Id,
            version.ContractId,
            version.VersionNumber,
            version.ChangeSummary,
            ClmJson.Parse(version.DiffPayload),
            ClmJson.Parse(version.SnapshotPayload),
            version.DocumentFileId,
            version.ContentHash,
            version.CreatedBy,
            version.CreatedAt);
    }

    /// <summary>Builds the view of a linked record.</summary>
    /// <param name="link">The link.</param>
    /// <returns>The view.</returns>
    public static ClmLinkedRecordDto PresentLink(ClmLinkedRecord link)
    {
        ArgumentNullException.ThrowIfNull(link);
        return new ClmLinkedRecordDto(
            link.Id,
            link.ContractId,
            link.ModuleCode,
            link.LinkedEntityType,
            link.LinkedEntityId,
            link.ExternalReference,
            ContractAmounts.Format4(link.CommittedAmount),
            ContractAmounts.Format4(link.ConsumedAmount),
            link.Currency,
            link.SyncIndexation,
            link.LastSyncedAt);
    }

    /// <summary>Builds the view of a signature workflow.</summary>
    /// <param name="workflow">The workflow.</param>
    /// <returns>The view.</returns>
    public static ClmSignatureWorkflowDto PresentWorkflow(ClmSignatureWorkflow workflow)
    {
        ArgumentNullException.ThrowIfNull(workflow);
        return new ClmSignatureWorkflowDto(
            workflow.Id,
            workflow.ContractId,
            workflow.ContractVersionId,
            workflow.EnvelopeId,
            workflow.GoverningLaw,
            workflow.Jurisdiction,
            workflow.RequiresDoubleSignatureArt1341,
            ClmJson.Parse(workflow.OnerousClauseIds) ?? EmptyArray(),
            ClmJson.Parse(workflow.OnerousClauseSummary) ?? EmptyArray(),
            workflow.Status,
            workflow.SignerName,
            workflow.SignerEmail,
            workflow.PrimarySignatureSignedAt,
            workflow.PrimarySignatureHash,
            workflow.DoubleSignatureSignedAt,
            workflow.DoubleSignatureHash,
            workflow.DoubleSignatureAcknowledgmentText,
            workflow.SentAt,
            workflow.CompletedAt);
    }

    /// <summary>Builds the full view of a contract: the owner name and every related row.</summary>
    /// <param name="contract">The contract.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The view.</returns>
    public Task<ClmContractDto> PresentAsync(ClmContractAgreement contract, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(contract);
        return PresentCoreAsync(contract, cancellationToken);
    }

    /// <summary>Builds the 360 degree view of a contract.</summary>
    /// <param name="contract">The contract.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The view.</returns>
    public async Task<ClmContractDetailDto> PresentDetailAsync(ClmContractAgreement contract, CancellationToken cancellationToken)
    {
        var view = await PresentAsync(contract, cancellationToken).ConfigureAwait(false);
        var byModule = ClmLinkedModules.All.ToDictionary(
            code => code,
            code =>
            {
                var subset = view.LinkedRecords!.Where(l => string.Equals(l.ModuleCode, code, StringComparison.Ordinal)).ToList();
                return new ClmModuleTotalsDto(
                    subset.Count,
                    ContractAmounts.Format4(subset.Sum(l => decimal.Parse(l.CommittedAmount, System.Globalization.CultureInfo.InvariantCulture))),
                    ContractAmounts.Format4(subset.Sum(l => decimal.Parse(l.ConsumedAmount, System.Globalization.CultureInfo.InvariantCulture))));
            },
            StringComparer.Ordinal);
        var summary = new ClmFinancialSummaryDto(
            view.TotalContractValue,
            view.ConsumedContractValue,
            view.RemainingValue,
            view.BurnDownPercentage,
            view.Currency,
            byModule);
        return new ClmContractDetailDto(view, view.DaysUntilCancellationDeadline, view.RadarBucket, summary);
    }

    /// <summary>Gets the name of a user.</summary>
    /// <param name="userId">The user, or null.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The name, or null when the user is unknown.</returns>
    public async Task<string?> OwnerNameAsync(Guid? userId, CancellationToken cancellationToken) =>
        userId is { } id ? (await users.FindAsync(id, cancellationToken).ConfigureAwait(false))?.Name : null;

    private static JsonElement EmptyArray()
    {
        using var document = JsonDocument.Parse("[]");
        return document.RootElement.Clone();
    }

    private async Task<ClmContractDto> PresentCoreAsync(ClmContractAgreement contract, CancellationToken cancellationToken)
    {
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var clauseRows = await clauses.ListAsync(c => c.ContractId == contract.Id, cancellationToken).ConfigureAwait(false);
        var obligationRows = await obligations.ListAsync(o => o.ContractId == contract.Id, cancellationToken).ConfigureAwait(false);
        var versionRows = await versions.ListAsync(v => v.ContractId == contract.Id, cancellationToken).ConfigureAwait(false);
        var linkRows = await links.ListAsync(l => l.ContractId == contract.Id, cancellationToken).ConfigureAwait(false);
        var workflowRows = await workflows.ListAsync(w => w.ContractId == contract.Id, cancellationToken).ConfigureAwait(false);
        return PresentBase(contract, today) with
        {
            OwnerName = await OwnerNameAsync(contract.OwnerUserId, cancellationToken).ConfigureAwait(false),
            ClausesCount = clauseRows.Count,
            Clauses = [.. clauseRows.OrderBy(c => c.SortOrder).Select(PresentClause)],
            Obligations = [.. obligationRows.OrderBy(o => o.DueDate).Select(PresentObligation)],
            Versions = [.. versionRows.OrderByDescending(v => v.VersionNumber).Select(PresentVersion)],
            LinkedRecords = [.. linkRows.OrderBy(l => l.ModuleCode, StringComparer.Ordinal).Select(PresentLink)],
            SignatureWorkflows = [.. workflowRows.OrderByDescending(w => w.CreatedAt).Select(PresentWorkflow)],
        };
    }
}
