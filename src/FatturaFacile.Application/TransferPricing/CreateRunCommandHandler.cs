// <copyright file="CreateRunCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.TransferPricing;
using MediatR;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>Handles <see cref="CreateRunCommand"/>.</summary>
/// <param name="simulator">The simulator.</param>
/// <param name="writer">The run writer.</param>
/// <param name="runs">The runs.</param>
/// <param name="directory">The active tenant.</param>
/// <param name="views">The views.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateRunCommandHandler(RunSimulator simulator, RunWriter writer, IRepository<TransferPricingRun> runs, ConsolidationTenantDirectory directory, RunViews views, IUnitOfWork unitOfWork)
    : IRequestHandler<CreateRunCommand, RunDetailDto>
{
    /// <inheritdoc/>
    public Task<RunDetailDto> Handle(CreateRunCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RunDetailDto> HandleCoreAsync(CreateRunCommand request, CancellationToken cancellationToken)
    {
        var context = await simulator.ResolveAsync(request.Input, cancellationToken).ConfigureAwait(false);
        var allocation = await simulator.ComputeAsync(context, exceptRunId: null, cancellationToken).ConfigureAwait(false);
        var year = context.To.Year;
        var sequence = (await runs.ListAsync(r => r.FiscalYear == year, cancellationToken).ConfigureAwait(false)).Count + 1;
        var run = new TransferPricingRun
        {
            GroupId = context.Agreements[0].GroupId,
            ProviderCompanyId = context.Agreements[0].ProviderCompanyId,
            ProviderTenantId = directory.ActiveTenantId!.Value,
            RunCode = string.Create(CultureInfo.InvariantCulture, $"TP-{year}-{sequence:D4}"),
            PeriodStart = context.From,
            PeriodEnd = context.To,
            FiscalYear = year,
            PeriodKind = context.PeriodKind,
            RunType = TransferPricingRunVocabulary.Regular,
            Status = TransferPricingRunVocabulary.Simulated,
            AgreementIds = [.. context.Agreements.Select(a => a.Id)],
            Currency = context.Currency,
            ExchangeRate = context.ExchangeRate,
            Notes = request.Input.Notes,
        };
        await runs.AddAsync(run, cancellationToken).ConfigureAwait(false);
        await writer.ApplyAsync(run, allocation, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await views.DetailAsync(run, cancellationToken).ConfigureAwait(false);
    }
}
