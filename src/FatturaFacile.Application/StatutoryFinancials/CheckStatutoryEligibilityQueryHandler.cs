// <copyright file="CheckStatutoryEligibilityQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using MediatR;

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>Handles <see cref="CheckStatutoryEligibilityQuery"/>.</summary>
/// <param name="access">The lookups of dossiers.</param>
/// <param name="builder">The statements.</param>
/// <param name="processor">The computations.</param>
/// <param name="translator">The dictionary.</param>
public sealed class CheckStatutoryEligibilityQueryHandler(
    DossierAccess access,
    StatementBuilder builder,
    DossierProcessor processor,
    ITranslator translator)
    : IRequestHandler<CheckStatutoryEligibilityQuery, EligibilityCheckDto>
{
    /// <inheritdoc/>
    public Task<EligibilityCheckDto> Handle(CheckStatutoryEligibilityQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<EligibilityCheckDto> HandleCoreAsync(CheckStatutoryEligibilityQuery request, CancellationToken cancellationToken)
    {
        var dossier = await access.GetAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var standard = request.Standard ?? dossier.AccountingStandard;
        var strategy = StatutoryStandards.For(standard);
        var statements = await access.RequestAsync(dossier, standard, cancellationToken).ConfigureAwait(false);
        var bundle = await builder.BuildAsync(statements, cancellationToken).ConfigureAwait(false);
        var metrics = await processor.MetricsAsync(bundle, statements.Year, cancellationToken).ConfigureAwait(false);
        var check = strategy.EvaluateEligibility(metrics, standard);
        var texts = await StatutoryTexts.LoadAsync(translator, dossier.Locale, cancellationToken).ConfigureAwait(false);
        var parameters = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["assets_limit"] = check.Limits.AssetsLimit,
            ["revenue_limit"] = check.Limits.RevenueLimit,
            ["employees_limit"] = check.Limits.EmployeesLimit.ToString(CultureInfo.InvariantCulture),
        };
        return new EligibilityCheckDto
        {
            RecommendedStandard = check.RecommendedStandard,
            ChosenAllowed = check.ChosenAllowed,
            Exceeded = check.Exceeded,
            Limits = check.Limits,
            MessageKey = check.MessageKey,
            Warnings = [.. check.Warnings.Select(w => w with { Message = texts.Render(w.Code, w.Params).Body })],
            RequiredStatements = check.RequiredStatements,
            Metrics = metrics,
            Message = texts.Render(check.MessageKey, parameters),
            CashFlowRequired = strategy.CashFlowRequired(standard, metrics),
        };
    }
}
