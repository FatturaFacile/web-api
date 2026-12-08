// <copyright file="ItalianVatPlafondExceededAlertHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Operations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ItalianVat.Plafond;

/// <summary>
/// Alerts the users of the tenant that the plafond was exceeded, once per mode and period.
/// </summary>
/// <param name="alerts">The alert repository.</param>
/// <param name="translator">The translator.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ItalianVatPlafondExceededAlertHandler(IRepository<Alert> alerts, ITranslator translator, IUnitOfWork unitOfWork)
    : INotificationHandler<ItalianVatPlafondExceededNotification>
{
    /// <inheritdoc/>
    public Task Handle(ItalianVatPlafondExceededNotification notification, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(notification);
        return HandleCoreAsync(notification.Assessment, cancellationToken);
    }

    private async Task HandleCoreAsync(ItalianVatExporterPlafondDto assessment, CancellationToken cancellationToken)
    {
        var marker = $"[plafond:{assessment.Mode}:{assessment.PeriodKey}]";
        if (await alerts.AnyAsync(a => a.Message != null && a.Message.Contains(marker), cancellationToken).ConfigureAwait(false))
        {
            return;
        }

        var deadline = assessment.RegularizationDeadline?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        var parameters = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["used"] = ItalianVatMoney.Text(assessment.Used),
            ["plafond"] = ItalianVatMoney.Text(assessment.Plafond),
            ["excess"] = ItalianVatMoney.Text(assessment.Excess),
            ["deadline"] = deadline,
        };
        var title = await translator.TranslateAsync("italian_vat.exporter_plafond.alert_title", locale: null, parameters, cancellationToken).ConfigureAwait(false)
            ?? $"Plafond exceeded: excess of {ItalianVatMoney.Text(assessment.Excess)}";
        var body = await translator.TranslateAsync("italian_vat.exporter_plafond.alert_body", locale: null, parameters, cancellationToken).ConfigureAwait(false)
            ?? $"Purchases without VAT ({ItalianVatMoney.Text(assessment.Used)}) exceed the plafond ({ItalianVatMoney.Text(assessment.Plafond)}). Regularize by {deadline}.";

        var alert = new Alert(title);
        alert.ChangeMessage($"{body} {marker}");
        alert.ChangeSeverity(AlertSeverity.Critical);
        await alerts.AddAsync(alert, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
