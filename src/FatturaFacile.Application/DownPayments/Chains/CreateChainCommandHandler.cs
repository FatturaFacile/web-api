// <copyright file="CreateChainCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DownPayments.Common;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.DownPayments;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.DownPayments.Chains;

/// <summary>
/// Handles <see cref="CreateChainCommand"/> (Laravel "ChainService::create"): the chain is numbered from its own series, its plan is
/// computed over the VAT rates of the source and its totals are derived.
/// </summary>
/// <param name="sources">The reader of the source documents.</param>
/// <param name="chains">The chains.</param>
/// <param name="installments">The installments.</param>
/// <param name="sequence">The document number series.</param>
/// <param name="calendar">The calendar of the company.</param>
/// <param name="ledger">The analytical ledger of the chain.</param>
/// <param name="reader">The reader of the graph.</param>
public sealed class CreateChainCommandHandler(
    ChainSourceResolver sources,
    IRepository<DownPaymentChain> chains,
    IRepository<DownPaymentInstallment> installments,
    IDocumentSequence sequence,
    ITenantCalendar calendar,
    ChainLedger ledger,
    ChainReader reader)
    : IRequestHandler<CreateChainCommand, ChainDetailDto>
{
    /// <inheritdoc/>
    public Task<ChainDetailDto> Handle(CreateChainCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ChainDetailDto> HandleCoreAsync(CreateChainCommand command, CancellationToken cancellationToken)
    {
        var plan = command.Plan;
        var type = plan.SourceType.Value!;
        var source = await sources.ResolveAsync(type, plan.SourceId.Value!.Value, plan.Contract.Value, cancellationToken).ConfigureAwait(false);
        if (await chains.AnyAsync(c => c.SourceType == type && c.SourceId == source.Id && c.Status != ChainStatuses.Cancelled, cancellationToken).ConfigureAwait(false))
        {
            throw DownPaymentErrors.ChainExistsForSource();
        }

        var inputs = ChainPlanInputs.Read(plan);
        var rows = inputs.Count == 0 ? [] : InstallmentPlanner.Compute(source.Bases, inputs);
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var number = await sequence.NextAsync(DocumentTypes.DownPaymentChain, today.Year, cancellationToken).ConfigureAwait(false);
        var chain = new DownPaymentChain(number.Number, type, source.Id, source.CustomerId, source.Currency, source.Jurisdiction);
        chain.DescribeSource(source.Number, source.SalesOrderId, source.CustomerName);
        chain.StoreSupply(DownPaymentJson.WriteBases(source.Bases), source.SupplyLines is { } lines ? DownPaymentJson.WriteSupply(lines) : null);
        chain.SetNotes(command.Notes.Value);
        await chains.AddAsync(chain, cancellationToken).ConfigureAwait(false);
        foreach (var row in rows)
        {
            var terms = new InstallmentTerms
            {
                MilestoneLabel = row.MilestoneLabel,
                TriggerType = row.TriggerType,
                DueDate = row.DueDate,
                CalculationMode = row.CalculationMode,
                Percentage = row.Percentage,
                AmountNet = row.AmountNet,
                AmountVat = row.AmountVat,
                AmountGross = row.AmountGross,
                InstrumentType = row.InstrumentType,
                VatBreakdownJson = DownPaymentJson.WriteSlices(row.VatBreakdown),
            };
            await installments.AddAsync(new DownPaymentInstallment(chain.Id, row.Sequence, terms), cancellationToken).ConfigureAwait(false);
        }

        _ = await ledger.RefreshAsync(chain, cancellationToken).ConfigureAwait(false);
        return await reader.DetailAsync(chain, cancellationToken).ConfigureAwait(false);
    }
}
