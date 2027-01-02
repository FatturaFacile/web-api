// <copyright file="ListCrmAutomationStepLogsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Automation;

/// <summary>Handles <see cref="ListCrmAutomationStepLogsQuery"/>.</summary>
/// <param name="enrollments">The enrolments.</param>
/// <param name="logs">The step log.</param>
/// <param name="translator">The translator.</param>
public sealed class ListCrmAutomationStepLogsQueryHandler(
    IRepository<CrmAutomationEnrollment> enrollments,
    IRepository<CrmAutomationStepLog> logs,
    ITranslator translator)
    : IRequestHandler<ListCrmAutomationStepLogsQuery, IReadOnlyList<CrmAutomationStepLogDto>>
{
    private static readonly string[] Translated =
    [
        CrmAutomationLogMessages.NoConsent,
        CrmAutomationLogMessages.NoEmail,
        CrmAutomationLogMessages.OwnerTask,
        CrmAutomationLogMessages.SendFailed,
    ];

    /// <inheritdoc/>
    public Task<IReadOnlyList<CrmAutomationStepLogDto>> Handle(ListCrmAutomationStepLogsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<CrmAutomationStepLogDto>> HandleCoreAsync(ListCrmAutomationStepLogsQuery request, CancellationToken cancellationToken)
    {
        var id = request.EnrollmentId;
        if (!await enrollments.AnyAsync(e => e.Id == id, cancellationToken).ConfigureAwait(false))
        {
            throw EntityNotFoundException.For(nameof(CrmAutomationEnrollment), id);
        }

        var rows = await logs.ListAsync(l => l.EnrollmentId == id, cancellationToken).ConfigureAwait(false);
        var answers = new List<CrmAutomationStepLogDto>(rows.Count);
        foreach (var log in rows.OrderBy(l => l.ExecutedAt).ThenBy(l => l.Position))
        {
            var message = log.Message is { } code && Translated.Contains(code, StringComparer.Ordinal)
                ? await translator.TranslateAsync("crm.automation_log." + code, locale: null, parameters: null, cancellationToken).ConfigureAwait(false) ?? log.Message
                : log.Message;
            answers.Add(new CrmAutomationStepLogDto(log.Id, log.EnrollmentId, log.Position, log.StepType, log.Status, message, log.ExecutedAt));
        }

        return answers;
    }
}
