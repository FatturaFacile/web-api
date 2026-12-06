// <copyright file="RequisitionRfqConverter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Buying.Requisitions;

/// <summary>
/// Creates the draft request for quotation of a conversion (Laravel "Mod045Mod046ConversionAdapter::convertToRfq" and
/// "CreateRfqHandler"): the RFQ takes the next number of the gapless "rfq" series, the invited suppliers must be allowed to
/// receive orders (without any supplier the first active one is invited), and the quantity of every line that stands for one
/// requisition line is locked for the RFQ.
/// </summary>
/// <param name="rfqs">The RFQs.</param>
/// <param name="rfqLines">The RFQ lines.</param>
/// <param name="inviter">The chooser of the invited suppliers.</param>
/// <param name="journal">The numbering and the event log of the RFQs.</param>
/// <param name="access">The authorization rules (the caller becomes the buyer).</param>
/// <param name="tenants">The tenant provider.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RequisitionRfqConverter(
    IRepository<Rfq> rfqs,
    IRepository<RfqLine> rfqLines,
    RfqSupplierInviter inviter,
    RfqJournal journal,
    RequisitionAccess access,
    ITenantProvider tenants,
    IUnitOfWork unitOfWork)
{
    private const int DefaultDeadlineDays = 14;
    private const int DescriptionMaxLength = 255;

    /// <summary>
    /// Creates the draft RFQ.
    /// </summary>
    /// <param name="plan">The checked plan.</param>
    /// <param name="documentLines">The lines of the RFQ (consolidated or not).</param>
    /// <param name="command">The conversion request.</param>
    /// <param name="now">The current instant.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The RFQ created, saved, with its line identifiers.</returns>
    /// <exception cref="Exceptions.RequestValidationException">A supplier is unknown or may not receive orders, or none is available (422).</exception>
    public Task<ConvertedDocument> CreateAsync(ConversionPlan plan, IReadOnlyList<PreparedConversionLine> documentLines, ConvertRequisitionsCommand command, DateTime now, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(plan);
        ArgumentNullException.ThrowIfNull(documentLines);
        ArgumentNullException.ThrowIfNull(command);
        return CreateCoreAsync(plan, documentLines, command, now, cancellationToken);
    }

    private static string Truncate(string text) => text.Length <= DescriptionMaxLength ? text : text[..DescriptionMaxLength];

    private static DateTime EndOfDay(DateTime day) => day.Date.AddDays(1).AddSeconds(-1);

    private static DateTime DeadlineOf(DateTime? requested, DateTime now) =>
        requested switch
        {
            null => EndOfDay(now.AddDays(DefaultDeadlineDays)),
            { TimeOfDay.Ticks: 0 } day => EndOfDay(day),
            { } instant => instant,
        };

    private async Task<ConvertedDocument> CreateCoreAsync(ConversionPlan plan, IReadOnlyList<PreparedConversionLine> documentLines, ConvertRequisitionsCommand command, DateTime now, CancellationToken cancellationToken)
    {
        var requested = command.SupplierIds ?? (command.SupplierId is { } single ? [single] : []);
        var invited = await inviter.ResolveAsync(requested, cancellationToken).ConfigureAwait(false);
        var number = await journal.NextNumberAsync(now.Year, cancellationToken).ConfigureAwait(false);
        var numbers = plan.Prepared.Select(p => p.RequisitionNumber).Distinct(StringComparer.Ordinal).ToList();
        var title = string.IsNullOrWhiteSpace(command.Title) ? "RFQ from " + string.Join(", ", numbers) : command.Title.Trim();
        var rfq = new Rfq(number, title);
        rfq.AssignTenant(tenants.TenantId);
        rfq.Revise(new RfqHeader(
            title,
            Description: null,
            plan.Currency,
            Incoterms: null,
            DeadlineOf(command.SubmissionDeadline, now),
            command.ExpectedDeliveryDate,
            EvaluationWeights.Default,
            SealedBidding: false,
            documentLines.Select(l => l.CostCenterId).FirstOrDefault(c => c is not null),
            command.Notes));
        rfq.SetOrigin(plan.Requisitions.Count == 1 ? plan.Requisitions[0].Id : null, access.RequireUserId());
        await rfqs.AddAsync(rfq, cancellationToken).ConfigureAwait(false);
        var lineIds = new List<Guid>();
        for (var index = 0; index < documentLines.Count; index++)
        {
            lineIds.Add(await AddLineAsync(rfq, index, documentLines[index], plan, cancellationToken).ConfigureAwait(false));
        }

        await inviter.InviteAsync(rfq, invited, cancellationToken).ConfigureAwait(false);
        await journal.RecordCreatedAsync(rfq.Id, number, invited.Count, documentLines.Count, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new ConvertedDocument(rfq.Id, number, lineIds);
    }

    private async Task<Guid> AddLineAsync(Rfq rfq, int index, PreparedConversionLine source, ConversionPlan plan, CancellationToken cancellationToken)
    {
        var line = new RfqLine(rfq.Id, index + 1, Truncate(source.Description), source.Quantity);
        line.AssignTenant(tenants.TenantId);
        var single = source.SourceLineIds.Count > 1 ? null : (Guid?)source.RequisitionLineId;
        var sku = source.CatalogItemId?.ToString();
        line.SetDetails(new RfqLineDetails(
            single,
            ItemId: null,
            sku,
            sku,
            "Source PR: " + source.RequisitionNumber,
            source.UnitOfMeasure,
            source.EstimatedUnitPrice > 0m ? source.EstimatedUnitPrice : null,
            source.RequestedDeliveryDate));
        await rfqLines.AddAsync(line, cancellationToken).ConfigureAwait(false);
        if (single is { } requisitionLineId && plan.Lines.TryGetValue(requisitionLineId, out var requisitionLine))
        {
            requisitionLine.LockForRfq(source.Quantity);
        }

        return line.Id;
    }
}
