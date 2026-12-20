// <copyright file="DeliveryNotePrintDocumentData.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.PrintDesigner;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>Reads a delivery note for the preview of a DDT template.</summary>
/// <param name="notes">The delivery notes.</param>
/// <param name="items">The delivery note lines.</param>
/// <param name="contacts">The customers.</param>
/// <param name="addresses">The addresses of the customers.</param>
public sealed class DeliveryNotePrintDocumentData(
    IRepository<DeliveryNote> notes,
    IRepository<DeliveryNoteItem> items,
    IRepository<Contact> contacts,
    IRepository<ContactAddress> addresses) : IPrintDocumentData
{
    /// <inheritdoc/>
    public bool Supports(string documentType) => string.Equals(documentType, PrintDocumentTypes.DeliveryNoteDdt, StringComparison.Ordinal);

    /// <inheritdoc/>
    public async Task<PrintRenderData?> LoadAsync(Guid documentId, CancellationToken cancellationToken)
    {
        var note = await notes.GetByIdAsync(documentId, cancellationToken).ConfigureAwait(false);
        if (note is null)
        {
            return null;
        }

        var contact = await contacts.GetByIdAsync(note.ContactId, cancellationToken).ConfigureAwait(false);
        var address = PrintContactAddresses.Pick(await addresses.ListAsync(a => a.ContactId == note.ContactId, cancellationToken).ConfigureAwait(false));
        var rows = (await items.ListAsync(item => item.DeliveryNoteId == documentId, cancellationToken).ConfigureAwait(false)).OrderBy(item => item.Position).ToList();
        var language = PrintRecipientLocale.Resolve(contact?.DocumentLanguage, documentLocale: null, contact?.Country);
        var values = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["Document.Number"] = note.DdtNumber,
            ["Document.Date"] = PrintValueFormat.Date(note.Date),
            ["Document.Type"] = PrintDocumentTypes.DeliveryNoteDdt,
            ["Document.Language"] = language,
            ["Document.Notes"] = note.Notes ?? string.Empty,
            ["Transport.Reason"] = note.TransportReason,
            ["Transport.GoodsAppearance"] = note.GoodsAppearance,
            ["Transport.PackagesCount"] = note.PackagesCount.ToString(CultureInfo.InvariantCulture),
            ["Transport.GrossWeight"] = note.GrossWeightKg is { } gross ? PrintValueFormat.Quantity(gross) : string.Empty,
            ["Transport.NetWeight"] = note.NetWeightKg is { } net ? PrintValueFormat.Quantity(net) : string.Empty,
            ["Transport.StartDateTime"] = PrintValueFormat.Moment(note.DepartureTime),
            ["Transport.Port"] = note.ShippingTerms ?? string.Empty,
            ["Transport.Carrier"] = note.CarrierName ?? string.Empty,
            ["Transport.LicensePlate"] = note.CarrierLicensePlate ?? string.Empty,
            ["Transport.DestinationAddress"] = note.ShippingAddress ?? string.Empty,
        };
        PrintContactValues.Apply(values, contact, address);
        var lines = rows.ConvertAll(item => (IReadOnlyDictionary<string, string>)new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["Line.Position"] = item.Position.ToString(CultureInfo.InvariantCulture),
            ["Line.Description"] = item.Description,
            ["Line.Quantity"] = PrintValueFormat.Quantity(item.Quantity),
            ["Line.Unit"] = item.Uom ?? string.Empty,
        });
        return new PrintRenderData(values, lines, language);
    }
}
