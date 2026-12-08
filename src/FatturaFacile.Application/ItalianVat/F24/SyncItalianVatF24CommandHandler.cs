// <copyright file="SyncItalianVatF24CommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ItalianVat;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ItalianVat.F24;

/// <summary>
/// Handles <see cref="SyncItalianVatF24Command"/>.
/// </summary>
/// <param name="settlements">The withholding settlements.</param>
/// <param name="lines">The settlement lines.</param>
/// <param name="payments">The F24 payments.</param>
/// <param name="reader">The reader.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SyncItalianVatF24CommandHandler(
    IRepository<WithholdingSettlement> settlements,
    IRepository<WithholdingSettlementLine> lines,
    IRepository<ItalianVatF24Payment> payments,
    ItalianVatF24Reader reader,
    IUnitOfWork unitOfWork) : IRequestHandler<SyncItalianVatF24Command, IReadOnlyList<ItalianVatF24Dto>>
{
    /// <summary>The tax code of the self-employed, used when a register line carries none.</summary>
    public const string DefaultTaxCode = "1040";

    /// <inheritdoc />
    public Task<IReadOnlyList<ItalianVatF24Dto>> Handle(SyncItalianVatF24Command request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Year, cancellationToken);
    }

    private async Task<IReadOnlyList<ItalianVatF24Dto>> HandleCoreAsync(int year, CancellationToken cancellationToken)
    {
        var found = (await settlements.ListAsync(s => s.Year == year, cancellationToken).ConfigureAwait(false)).OrderBy(s => s.Month).ToList();
        var ids = found.ConvertAll(s => s.Id);
        var register = await lines.ListAsync(l => ids.Contains(l.WithholdingSettlementId), cancellationToken).ConfigureAwait(false);
        var existing = (await payments.ListAsync(p => p.Year == year, cancellationToken).ConfigureAwait(false))
            .ToDictionary(p => (p.Month, p.TaxCode));
        var byTaxCode = register.ToLookup(l => l.WithholdingSettlementId);
        HashSet<Guid> added = [];
        HashSet<ItalianVatF24Payment> changed = [];

        foreach (var settlement in found)
        {
            var paid = string.Equals(settlement.Status, WithholdingSettlementStatuses.Paid, StringComparison.Ordinal);
            foreach (var code in byTaxCode[settlement.Id].GroupBy(l => string.IsNullOrEmpty(l.F24Code) ? DefaultTaxCode : l.F24Code, StringComparer.Ordinal))
            {
                if (!existing.TryGetValue((settlement.Month, code.Key), out var payment))
                {
                    payment = new ItalianVatF24Payment(year, settlement.Month, code.Key);
                    existing[(settlement.Month, code.Key)] = payment;
                    _ = added.Add(payment.Id);
                }

                payment.Align(settlement.Id, ItalianVatMoney.Round2(code.Sum(l => l.WithheldAmount)), settlement.DueDate, paid, settlement.PaymentDate);
                _ = changed.Add(payment);
            }
        }

        foreach (var payment in changed)
        {
            if (added.Contains(payment.Id))
            {
                await payments.AddAsync(payment, cancellationToken).ConfigureAwait(false);
            }
            else
            {
                payments.Update(payment);
            }
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var rows = await reader.ListAsync(year, cancellationToken).ConfigureAwait(false);
        return [.. rows.Select(ItalianVatF24Dto.From)];
    }
}
