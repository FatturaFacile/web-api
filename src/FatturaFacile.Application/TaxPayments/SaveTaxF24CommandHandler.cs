// <copyright file="SaveTaxF24CommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.TaxPayments;
using MediatR;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>
/// Handles <see cref="SaveTaxF24Command"/>: totals, subtotals, net balance and channel are recomputed from the lines, the offset credits
/// are reserved, and a changed delegation goes back to draft.
/// </summary>
/// <param name="store">The delegations.</param>
/// <param name="delegations">The delegations, to add one.</param>
/// <param name="lines">The lines.</param>
/// <param name="counters">The reference counters.</param>
/// <param name="reservations">The credits.</param>
/// <param name="profiles">The fiscal profile.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveTaxF24CommandHandler(
    TaxF24Store store,
    IRepository<TaxF24Delegation> delegations,
    IRepository<TaxF24Line> lines,
    IRepository<TaxF24Counter> counters,
    TaxCreditReservations reservations,
    TaxpayerProfiles profiles,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SaveTaxF24Command, TaxF24Dto>
{
    /// <inheritdoc/>
    public Task<TaxF24Dto> Handle(SaveTaxF24Command request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static TaxF24Line ToLine(Guid delegationId, TaxF24LineInput input, int position) => new()
    {
        DelegationId = delegationId,
        Section = input.Section!,
        TaxCode = input.TaxCode!,
        EntityCode = input.EntityCode,
        Installment = input.Installment,
        ReferenceNumber = input.ReferenceNumber,
        ReferenceYear = input.ReferenceYear,
        DebitAmount = Math.Round(input.DebitAmount ?? 0m, 2, MidpointRounding.AwayFromZero),
        CreditAmount = Math.Round(input.CreditAmount ?? 0m, 2, MidpointRounding.AwayFromZero),
        Source = input.Source ?? "manual",
        SourceId = input.SourceId,
        TaxCreditId = input.TaxCreditId,
        RavvedimentoReferenceId = input.RavvedimentoReferenceId,
        Position = position,
    };

    private static void Total(TaxF24Delegation delegation, IReadOnlyList<TaxF24Line> rows, string? requestedChannel)
    {
        delegation.SectionSubtotals = JsonSerializer.Serialize(TaxF24Rules.Subtotals(rows));
        delegation.TotalDebit = rows.Sum(l => l.DebitAmount);
        delegation.TotalCreditOffset = rows.Sum(l => l.CreditAmount);
        delegation.FinalNetBalance = delegation.TotalDebit - delegation.TotalCreditOffset;
        delegation.TransmissionChannel = TaxF24Rules.ResolveChannel(rows, requestedChannel ?? delegation.TransmissionChannel);
    }

    private async Task<TaxF24Dto> HandleCoreAsync(SaveTaxF24Command request, CancellationToken cancellationToken)
    {
        var delegation = request.Id is { } id
            ? await store.RequireEditableAsync(id, cancellationToken).ConfigureAwait(false)
            : await CreateAsync(request, cancellationToken).ConfigureAwait(false);
        ApplyHeader(delegation, request);

        var rows = request.Id is null
            ? []
            : await store.LinesOfAsync(delegation.Id, cancellationToken).ConfigureAwait(false);
        if (request.Lines is { HasValue: true, Value: { } inputs })
        {
            rows = await ReplaceAsync(delegation.Id, rows, inputs, cancellationToken).ConfigureAwait(false);
        }

        Total(delegation, rows, request.TransmissionChannel);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return store.Present(delegation, rows);
    }

    private static void ApplyHeader(TaxF24Delegation delegation, SaveTaxF24Command request)
    {
        delegation.ModelType = request.ModelType ?? delegation.ModelType;
        delegation.PaymentDueDate = request.PaymentDueDate ?? delegation.PaymentDueDate;
        delegation.TaxpayerFiscalCode = request.TaxpayerFiscalCode?.ToUpperInvariant() ?? delegation.TaxpayerFiscalCode;
        delegation.VatNumber = request.VatNumber ?? delegation.VatNumber;
        delegation.TaxpayerName = request.TaxpayerName ?? delegation.TaxpayerName;
        delegation.BankAccountId = request.BankAccountId ?? delegation.BankAccountId;
        delegation.Status = TaxF24Statuses.Draft;
    }

    private async Task<TaxF24Delegation> CreateAsync(SaveTaxF24Command request, CancellationToken cancellationToken)
    {
        var profile = await profiles.CurrentAsync(cancellationToken).ConfigureAwait(false);
        var fiscalCode = request.TaxpayerFiscalCode ?? profile.FiscalCode;
        if (string.IsNullOrEmpty(fiscalCode))
        {
            throw TaxPaymentErrors.ProfileMissing();
        }

        var delegation = new TaxF24Delegation
        {
            Reference = await NextReferenceAsync(request.PaymentDueDate!.Value.Year, cancellationToken).ConfigureAwait(false),
            TaxpayerFiscalCode = fiscalCode.ToUpperInvariant(),
            VatNumber = profile.VatNumber,
            TaxpayerName = profile.TaxpayerName,
        };
        await delegations.AddAsync(delegation, cancellationToken).ConfigureAwait(false);
        return delegation;
    }

    private async Task<string> NextReferenceAsync(int year, CancellationToken cancellationToken)
    {
        var found = await counters.ListAsync(c => c.Year == year, cancellationToken).ConfigureAwait(false);
        var counter = found.Count == 0 ? null : await counters.GetByIdAsync(found[0].Id, cancellationToken).ConfigureAwait(false);
        if (counter is null)
        {
            counter = new TaxF24Counter { Year = year };
            await counters.AddAsync(counter, cancellationToken).ConfigureAwait(false);
        }

        counter.LastNumber++;
        return string.Create(CultureInfo.InvariantCulture, $"F24-{year}-{counter.LastNumber:0000}");
    }

    private async Task<IReadOnlyList<TaxF24Line>> ReplaceAsync(Guid delegationId, IReadOnlyList<TaxF24Line> current, IReadOnlyList<TaxF24LineInput> inputs, CancellationToken cancellationToken)
    {
        await reservations.ReleaseAsync(current, cancellationToken).ConfigureAwait(false);
        foreach (var line in current)
        {
            lines.Remove(line);
        }

        IReadOnlyList<TaxF24Line> rows = [.. inputs.Select((input, position) => ToLine(delegationId, input, position))];
        await reservations.ReserveAsync(rows, cancellationToken).ConfigureAwait(false);
        foreach (var line in rows)
        {
            await lines.AddAsync(line, cancellationToken).ConfigureAwait(false);
        }

        return rows;
    }
}
