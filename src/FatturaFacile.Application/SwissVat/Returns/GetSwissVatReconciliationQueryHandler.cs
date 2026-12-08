// <copyright file="GetSwissVatReconciliationQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.SwissVat.Setup;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SwissVat;
using MediatR;

namespace FatturaFacile.Application.SwissVat.Returns;

/// <summary>
/// Handles <see cref="GetSwissVatReconciliationQuery"/>: the stored quadratura report and source lines of the return with its box
/// schedule, labelled in the language of the caller.
/// </summary>
/// <param name="returns">The return repository.</param>
/// <param name="translator">The translator.</param>
public sealed class GetSwissVatReconciliationQueryHandler(IRepository<SwissVatReturn> returns, ITranslator translator)
    : IRequestHandler<GetSwissVatReconciliationQuery, SwissVatReconciliationDto>
{
    /// <inheritdoc/>
    public Task<SwissVatReconciliationDto> Handle(GetSwissVatReconciliationQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SwissVatReconciliationDto> HandleCoreAsync(GetSwissVatReconciliationQuery query, CancellationToken cancellationToken)
    {
        var swissReturn = await returns.GetByIdAsync(query.Id, cancellationToken).ConfigureAwait(false) ?? throw SwissVatRefusals.ReturnMissing();
        var boxes = SwissVatReturnJson.ReadBoxes(swissReturn.AfcBoxesJson);
        Dictionary<string, string> labels = [with(StringComparer.Ordinal)];
        foreach (var box in boxes)
        {
            var key = SwissVatReconciliation.BoxLabelPrefix + box.Code;
            var label = await translator.TranslateAsync(key, cancellationToken: cancellationToken).ConfigureAwait(false);
            if (label is not null)
            {
                labels[key] = label;
            }
        }

        return new SwissVatReconciliationDto(
            swissReturn.Id,
            swissReturn.PeriodLabel,
            swissReturn.AccountingMethod,
            swissReturn.QuadraturaPassed,
            SwissVatReturnJson.Document(swissReturn.QuadraturaReportJson, "{}"),
            SwissVatReconciliation.Schedule(boxes, labels),
            SwissVatReturnJson.Document(swissReturn.ReconciliationLinesJson, "[]"));
    }
}
