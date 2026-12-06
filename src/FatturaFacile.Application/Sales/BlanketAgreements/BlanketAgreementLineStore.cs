// <copyright file="BlanketAgreementLineStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.BlanketAgreements;

/// <summary>
/// Reads and writes the lines of a blanket agreement and computes the committed amount from them (Laravel
/// "BlanketAgreementService::replaceLines").
/// </summary>
/// <param name="lines">The line repository.</param>
/// <param name="tenants">The tenant provider.</param>
public sealed class BlanketAgreementLineStore(IRepository<BlanketAgreementLine> lines, ITenantProvider tenants)
{
    /// <summary>
    /// The description of a line sent without one.
    /// </summary>
    public const string DefaultDescription = "Agreement line";

    /// <summary>
    /// Lists the lines of an agreement in line number order.
    /// </summary>
    /// <param name="agreementId">The agreement.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lines.</returns>
    public async Task<IReadOnlyList<BlanketAgreementLine>> ListAsync(Guid agreementId, CancellationToken cancellationToken)
    {
        var rows = await lines.ListAsync(l => l.BlanketAgreementId == agreementId, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderBy(l => l.LineNumber).ThenBy(l => l.Id)];
    }

    /// <summary>
    /// Writes the lines of an agreement (replacing the stored ones when asked) and stores the committed amount on it: the
    /// amount given for a value based agreement, else the sum of the line amounts.
    /// </summary>
    /// <param name="agreement">The agreement.</param>
    /// <param name="inputs">The validated request lines.</param>
    /// <param name="committedAmount">The committed amount stated by the request, when any.</param>
    /// <param name="replace">Whether the stored lines are removed first.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the lines are tracked.</returns>
    public Task WriteAsync(BlanketAgreement agreement, IReadOnlyList<BlanketAgreementLineInput> inputs, decimal? committedAmount, bool replace, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(agreement);
        ArgumentNullException.ThrowIfNull(inputs);
        return WriteCoreAsync(agreement, inputs, committedAmount, replace, cancellationToken);
    }

    private async Task WriteCoreAsync(BlanketAgreement agreement, IReadOnlyList<BlanketAgreementLineInput> inputs, decimal? committedAmount, bool replace, CancellationToken cancellationToken)
    {
        if (replace)
        {
            foreach (var stale in await lines.ListAsync(l => l.BlanketAgreementId == agreement.Id, cancellationToken).ConfigureAwait(false))
            {
                lines.Remove(stale);
            }
        }

        var valueBased = string.Equals(agreement.AgreementType, BlanketAgreementTypes.ValueBased, StringComparison.Ordinal);
        var tenant = agreement.TenantId ?? tenants.TenantId;
        var committed = 0m;
        for (var index = 0; index < inputs.Count; index++)
        {
            var input = inputs[index];
            var quantity = BlanketAgreementMath.Truncate(input.TargetQuantity ?? 0m);
            var price = BlanketAgreementMath.Truncate(input.UnitPrice ?? 0m);
            var discount = BlanketAgreementMath.Truncate(input.DiscountPercent ?? 0m);
            var net = BlanketAgreementMath.NetUnitPrice(price, discount);
            var amount = valueBased && input.TargetAmount is { } stated
                ? BlanketAgreementMath.Truncate(stated)
                : BlanketAgreementMath.Truncate(quantity * net);
            committed += amount;

            var line = new BlanketAgreementLine(agreement.Id, index + 1, string.IsNullOrWhiteSpace(input.Description) ? DefaultDescription : input.Description, quantity, price, input.TaxRate ?? 0m);
            line.AssignTenant(tenant);
            line.SetProduct(input.ProductId);
            line.SetUom(input.UnitOfMeasure);
            line.SetCommitment(discount, amount);
            line.SetDeliverySchedule(input.DeliverySchedule);
            await lines.AddAsync(line, cancellationToken).ConfigureAwait(false);
        }

        agreement.SetCommitted(valueBased && committedAmount is { } total ? total : committed);
    }
}
