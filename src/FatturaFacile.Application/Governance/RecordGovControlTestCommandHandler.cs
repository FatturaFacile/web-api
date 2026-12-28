// <copyright file="RecordGovControlTestCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.DocumentManagement;
using FatturaFacile.Domain.Governance;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Governance;

/// <summary>Handles <see cref="RecordGovControlTestCommand"/>.</summary>
/// <param name="access">The policy.</param>
/// <param name="rules">The control rules.</param>
/// <param name="runs">The tests.</param>
/// <param name="findings">The findings.</param>
/// <param name="documents">The documents.</param>
/// <param name="directory">The members.</param>
/// <param name="ledger">The ledger events.</param>
/// <param name="sequence">The progressive numbers.</param>
/// <param name="clock">The clock.</param>
/// <param name="translator">The translator.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RecordGovControlTestCommandHandler(GovernanceAccess access, GovernanceControls rules, IRepository<GovControlTestRun> runs, IRepository<GovFinding> findings, IRepository<DmsDocument> documents, GovernanceDirectory directory, GovernanceLedger ledger, IDocumentSequence sequence, GovernanceClock clock, ITranslator translator, IMapper mapper, IUnitOfWork unitOfWork) : IRequestHandler<RecordGovControlTestCommand, GovControlTestDto>
{
    private const int RetestDaysAfterFailure = 30;

    /// <inheritdoc/>
    public Task<GovControlTestDto> Handle(RecordGovControlTestCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Guid> RaiseFindingAsync(GovControl control, GovControlTestRun run, CancellationToken cancellationToken)
    {
        var parameters = new Dictionary<string, object?>(StringComparer.Ordinal) { ["code"] = control.Code, ["title"] = control.Title };
        var title = await translator.TranslateAsync("governance.control.finding_title", locale: null, parameters, cancellationToken).ConfigureAwait(false)
            ?? $"Control test not passed: {control.Code} {control.Title}";
        var number = await sequence.NextAsync(DocumentTypes.GovernanceFinding, clock.Today.Year, cancellationToken).ConfigureAwait(false);
        var finding = new GovFinding
        {
            Source = GovFindingSources.ControlTest,
            ControlId = control.Id,
            Title = title.Length > GovRisk.TitleMaxLength ? title[..GovRisk.TitleMaxLength] : title,
            Description = run.Notes,
            Severity = string.Equals(run.Result, GovTestResults.Fail, StringComparison.Ordinal) ? GovSeverities.High : GovSeverities.Medium,
            OwnerId = control.OwnerId,
            Code = number.Number,
        };
        await findings.AddAsync(finding, cancellationToken).ConfigureAwait(false);
        await ledger.RecordAsync(
            "GOV_FINDING_RAISED",
            nameof(GovFinding),
            finding.Id,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["severity"] = finding.Severity, ["source"] = finding.Source },
            cancellationToken).ConfigureAwait(false);
        return finding.Id;
    }

    private async Task<GovControlTestDto> HandleCoreAsync(RecordGovControlTestCommand request, CancellationToken cancellationToken)
    {
        var control = await rules.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        await access.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        if (!string.Equals(control.Status, GovControlStatuses.Active, StringComparison.Ordinal))
        {
            throw GovernanceErrors.TestNeedsActiveControl(control.Status);
        }

        var input = request.Input;
        List<Guid> evidence = [.. input.EvidenceDocumentIds ?? []];
        if (evidence.Count > 0 && await documents.CountAsync(d => evidence.Contains(d.Id), cancellationToken).ConfigureAwait(false) != evidence.Count)
        {
            throw GovernanceErrors.UnknownEvidence();
        }

        var run = new GovControlTestRun
        {
            ControlId = control.Id,
            TestedOn = input.TestedOn!.Value,
            TesterId = access.UserId,
            Result = input.Result!,
            SampleSize = input.SampleSize,
            ExceptionsFound = input.ExceptionsFound,
            Notes = input.Notes,
            EvidenceDocumentIds = evidence,
        };
        if (input.RaiseFinding == true && !string.Equals(run.Result, GovTestResults.Pass, StringComparison.Ordinal))
        {
            run.FindingId = await RaiseFindingAsync(control, run, cancellationToken).ConfigureAwait(false);
        }

        await runs.AddAsync(run, cancellationToken).ConfigureAwait(false);
        if (control.LastTestedAt is null || run.TestedOn >= control.LastTestedAt)
        {
            control.LastTestedAt = run.TestedOn;
            control.LastTestResult = run.Result;
            control.NextTestDueDate = string.Equals(run.Result, GovTestResults.Fail, StringComparison.Ordinal)
                ? run.TestedOn.AddDays(RetestDaysAfterFailure)
                : rules.NextTestDate(control, run.TestedOn);
        }

        await ledger.RecordAsync(
            "GOV_CONTROL_TESTED",
            GovernanceControls.ResourceType,
            control.Id,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["result"] = run.Result, ["evidence"] = evidence.Count, ["finding_id"] = run.FindingId },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var testers = await directory.ReferencesAsync([run.TesterId], cancellationToken).ConfigureAwait(false);
        return mapper.Map<GovControlTestDto>(run) with { Tester = run.TesterId is { } tester ? testers[tester] : null };
    }
}
