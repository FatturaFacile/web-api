// <copyright file="SaveIntrastatLineCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Intrastat;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Intrastat;

/// <summary>
/// Handles <see cref="SaveIntrastatLineCommand"/>: the declaration must not be submitted, a new line gets the next number of its section,
/// and a validated declaration goes back to draft.
/// </summary>
/// <param name="store">The declarations and the lines.</param>
/// <param name="lines">The lines, to add one.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveIntrastatLineCommandHandler(
    IntrastatDeclarationStore store,
    IRepository<IntrastatDeclarationLine> lines,
    IntrastatDeclarationPresenter presenter,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SaveIntrastatLineCommand, IntrastatLineDto>
{
    /// <inheritdoc/>
    public Task<IntrastatLineDto> Handle(SaveIntrastatLineCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static void Apply(IntrastatDeclarationLine line, SaveIntrastatLineCommand request)
    {
        line.PartnerCountryCode = request.PartnerCountryCode.Or(line.PartnerCountryCode);
        line.PartnerVatNumber = request.PartnerVatNumber.Or(line.PartnerVatNumber);
        line.AmountEur = Whole(request.AmountEur, line.AmountEur);
        line.AmountCurrency = Whole(request.AmountCurrency, line.AmountCurrency);
        line.TransactionNatureA = request.TransactionNatureA.Or(line.TransactionNatureA);
        line.TransactionNatureB = request.TransactionNatureB.Or(line.TransactionNatureB);
        line.Cn8Code = request.Cn8Code.Or(line.Cn8Code);
        line.NetMassKg = Whole(request.NetMassKg, line.NetMassKg);
        line.SupplementaryUnits = Whole(request.SupplementaryUnits, line.SupplementaryUnits);
        line.StatisticalValueEur = Whole(request.StatisticalValueEur, line.StatisticalValueEur);
        line.DeliveryTerms = request.DeliveryTerms.Or(line.DeliveryTerms);
        line.TransportMode = request.TransportMode.Or(line.TransportMode);
        line.GoodsCountryCode = request.GoodsCountryCode.Or(line.GoodsCountryCode);
        line.OriginCountryCode = request.OriginCountryCode.Or(line.OriginCountryCode);
        line.ProvinceCode = request.ProvinceCode.Or(line.ProvinceCode);
        line.InvoiceNumber = request.InvoiceNumber.Or(line.InvoiceNumber);
        line.InvoiceDate = request.InvoiceDate.Or(line.InvoiceDate);
        line.ServiceCode = request.ServiceCode.Or(line.ServiceCode);
        line.SupplyMode = request.SupplyMode.Or(line.SupplyMode);
        line.PaymentMethod = request.PaymentMethod.Or(line.PaymentMethod);
        line.PaymentCountryCode = request.PaymentCountryCode.Or(line.PaymentCountryCode);
        line.CorrectedMonth = request.CorrectedMonth.Or(line.CorrectedMonth);
        line.CorrectedQuarter = request.CorrectedQuarter.Or(line.CorrectedQuarter);
        line.CorrectedYear = request.CorrectedYear.Or(line.CorrectedYear);
        line.Sign = request.Sign.Or(line.Sign);
        line.CorrectedCustomsSection = request.CorrectedCustomsSection.Or(line.CorrectedCustomsSection);
        line.CorrectedProtocolYear = request.CorrectedProtocolYear.Or(line.CorrectedProtocolYear);
        line.CorrectedProtocolNumber = request.CorrectedProtocolNumber.Or(line.CorrectedProtocolNumber);
        line.CorrectedLineNumber = request.CorrectedLineNumber.Or(line.CorrectedLineNumber);
        line.IsCancellation = request.IsCancellation.Or(line.IsCancellation) ?? line.IsCancellation;
    }

    private static long? Whole(Optional<decimal?> value, long? current) => value.HasValue ? (long?)value.Value : current;

    private async Task<IntrastatLineDto> HandleCoreAsync(SaveIntrastatLineCommand request, CancellationToken cancellationToken)
    {
        var declaration = await store.RequireEditableAsync(request.DeclarationId, cancellationToken).ConfigureAwait(false);
        IntrastatDeclarationLine line;
        if (request.LineId is { } lineId)
        {
            line = await store.RequireLineAsync(declaration.Id, lineId, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            var section = request.Section.Or(IntrastatSections.Goods) ?? IntrastatSections.Goods;
            var existing = await store.LinesOfAsync(declaration.Id, cancellationToken).ConfigureAwait(false);
            var next = existing.Where(l => l.Section == section).Select(l => l.LineNumber).DefaultIfEmpty(0).Max() + 1;
            line = new IntrastatDeclarationLine { DeclarationId = declaration.Id, Section = section, LineNumber = next };
        }

        Apply(line, request);
        if (request.LineId is null)
        {
            await lines.AddAsync(line, cancellationToken).ConfigureAwait(false);
        }

        IntrastatDeclarationStore.ReopenIfValidated(declaration);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return presenter.PresentLine(line);
    }
}
