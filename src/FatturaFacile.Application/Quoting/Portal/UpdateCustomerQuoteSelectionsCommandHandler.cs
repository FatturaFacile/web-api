// <copyright file="UpdateCustomerQuoteSelectionsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Quoting.Common;
using FatturaFacile.Application.Quoting.Snapshots;
using FatturaFacile.Domain.Quoting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quoting.Portal;

/// <summary>
/// Handles <see cref="UpdateCustomerQuoteSelectionsCommand"/> (Laravel "UpdateCustomerQuoteSelectionsHandler"): only optional
/// lines and alternatives can be changed (422 otherwise); the choices are normalised so that every optional line has its flag
/// and every group of alternatives exactly one chosen line; the proposal becomes "negotiating" and its totals follow the choices.
/// </summary>
/// <param name="gate">The door of the portal.</param>
/// <param name="quotes">The quotes.</param>
/// <param name="audit">The audit trail.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateCustomerQuoteSelectionsCommandHandler(
    PublicQuoteGate gate,
    IRepository<CpqQuote> quotes,
    QuoteAuditTrail audit,
    IUnitOfWork unitOfWork) : IRequestHandler<UpdateCustomerQuoteSelectionsCommand, PublicProposalDto>
{
    /// <inheritdoc/>
    public Task<PublicProposalDto> Handle(UpdateCustomerQuoteSelectionsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PublicProposalDto> HandleCoreAsync(UpdateCustomerQuoteSelectionsCommand command, CancellationToken cancellationToken)
    {
        var quote = await gate.ResolveAsync(command.Token, command.Session, allowClosed: false, cancellationToken).ConfigureAwait(false);
        var snapshot = QuoteJson.ReadSnapshot(quote.FrozenSnapshot ?? throw QuotingErrors.InvalidLink());
        var lines = snapshot.Lines.ToDictionary(l => l.Id);

        var merged = new Dictionary<Guid, bool>();
        foreach (var (key, on) in command.Selections ?? new Dictionary<string, bool>(StringComparer.Ordinal))
        {
            var id = Guid.Parse(key);
            if (!lines.TryGetValue(id, out var line) || string.Equals(line.SelectionMode, CpqSelectionModes.Mandatory, StringComparison.Ordinal))
            {
                throw QuotingErrors.LockedSelection(key);
            }

            merged[id] = on;
        }

        // Normalise: every optional line gets its explicit flag and every alternative group exactly one chosen line.
        var included = QuotePricingCalculator.ResolveIncluded(snapshot.Lines, merged);
        var normalised = snapshot.Lines
            .Where(l => !string.Equals(l.SelectionMode, CpqSelectionModes.Mandatory, StringComparison.Ordinal))
            .ToDictionary(l => l.Id, l => included.GetValueOrDefault(l.Id));

        var priced = QuotePricingCalculator.Calculate(snapshot.Sections, snapshot.Lines, normalised, snapshot.Header.HeaderDiscountPercent, QuoteSnapshotBuilder.RoundingStep(quote));
        quote.Negotiate(QuoteJson.Write(normalised), priced.Totals.Net, priced.Totals.Tax, priced.Totals.Payable);
        quotes.Update(quote);
        _ = await audit.RecordAsync(
            quote,
            "option_toggled",
            "customer",
            command.IpAddress,
            new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["selections"] = normalised.ToDictionary(p => p.Key.ToString(), p => p.Value, StringComparer.Ordinal),
                ["total"] = priced.Totals.Payable.ToString(CultureInfo.InvariantCulture),
            },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return PublicQuoteViewBuilder.Build(quote, normalised);
    }
}
