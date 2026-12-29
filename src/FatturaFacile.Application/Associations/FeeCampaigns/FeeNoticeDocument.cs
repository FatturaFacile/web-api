// <copyright file="FeeNoticeDocument.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Common.Models;
using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Application.Strategies.Swiss;
using FatturaFacile.Application.SwissFiscal;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using IQrCodeEncoder = FatturaFacile.Application.Common.Interfaces.IQrCodeEncoder;
using ITranslator = FatturaFacile.Application.Abstractions.ITranslator;

namespace FatturaFacile.Application.Associations.FeeCampaigns;

/// <summary>
/// Prints the payment notices of a campaign as one PDF: Swiss QR-bills (with an optional open-amount donation slip) or
/// letters for the other channels, one page per slip or member.
/// </summary>
/// <param name="instalments">The instalments.</param>
/// <param name="addresses">The contact addresses.</param>
/// <param name="members">The members.</param>
/// <param name="names">The contacts of the members.</param>
/// <param name="jurisdiction">The company.</param>
/// <param name="encoder">The QR code encoder.</param>
/// <param name="translator">The translator.</param>
[System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one document, injected.")]
public sealed class FeeNoticeDocument(
    IRepository<AssociationFeeInstalment> instalments,
    IRepository<ContactAddress> addresses,
    IRepository<AssociationMember> members,
    FeeCampaignMemberNames names,
    AssociationJurisdiction jurisdiction,
    IQrCodeEncoder encoder,
    ITranslator translator)
{
    private const int MessageMaxLength = 140;
    private const int NameMaxLength = 70;
    private const int StreetMaxLength = 70;
    private const int NumberMaxLength = 16;
    private const int PostalCodeMaxLength = 16;
    private const int CityMaxLength = 35;

    /// <summary>Writes the notices of the charged items.</summary>
    /// <param name="campaign">The campaign.</param>
    /// <param name="items">The charged items.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The PDF.</returns>
    public Task<byte[]> WriteAsync(AssociationFeeCampaign campaign, IReadOnlyList<AssociationFeeCampaignItem> items, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(campaign);
        ArgumentNullException.ThrowIfNull(items);
        return WriteCoreAsync(campaign, items, cancellationToken);
    }

    private static AssociationFeeInstalment? FirstOpen(IEnumerable<AssociationFeeInstalment> schedule) => schedule
        .Where(i => string.Equals(i.Status, AssociationFeeInstalment.OpenStatus, StringComparison.Ordinal)
            || string.Equals(i.Status, AssociationFeeInstalment.PartialStatus, StringComparison.Ordinal))
        .OrderBy(i => i.Sequence)
        .FirstOrDefault();

    private static SwissQrBillAddress? Debtor(Contact? contact, IReadOnlyList<ContactAddress> own)
    {
        var address = own.OrderByDescending(a => a.IsDefault).ThenBy(a => a.Id).FirstOrDefault();
        if (contact is null || address is null)
        {
            return null;
        }

        var name = SwissQrText.Clean(contact.DisplayName, NameMaxLength);
        var street = SwissQrText.Clean(address.Street, StreetMaxLength);
        var number = SwissQrText.Clean(address.HouseNumber, NumberMaxLength);
        var postalCode = SwissQrText.Clean(address.PostalCode, PostalCodeMaxLength);
        var city = SwissQrText.Clean(address.City, CityMaxLength);
        var houseNumber = number.Length > 0 ? number : null;
        string[] required = [name, street, postalCode, city];
        return Array.Exists(required, value => value.Length == 0)
            ? null
            : new SwissQrBillAddress(name, street, houseNumber, postalCode, city, address.Country.ToUpperInvariant());
    }

    private static void EnsureSomethingToPrint(int count)
    {
        if (count == 0)
        {
            throw AssociationErrors.RuleViolation("association_finance.fee_notices_none", "There are no payment notices to print.");
        }
    }

    private static byte[] SlipPages(IReadOnlyList<(SwissQrBillRequest Request, QrCodeMatrix Modules)> slips, string language)
    {
        var canvas = new PdfCanvas();
        for (var index = 0; index < slips.Count; index++)
        {
            if (index > 0)
            {
                canvas.NewPage();
            }

            QrBillSlipPdf.Draw(canvas, slips[index].Request, billInformation: null, slips[index].Modules, language);
        }

        return canvas.ToPdf();
    }

    private static string DonationSeed(string seed, Guid itemId)
    {
        var digest = SHA256.HashData(Encoding.ASCII.GetBytes("donation" + itemId.ToString("N")));
        var suffix = string.Concat(digest.Take(4).Select(b => (b % 100).ToString("00", CultureInfo.InvariantCulture)));
        return $"{seed[..Math.Min(12, seed.Length)]}0{suffix}";
    }

    private async Task<byte[]> WriteCoreAsync(AssociationFeeCampaign campaign, IReadOnlyList<AssociationFeeCampaignItem> items, CancellationToken cancellationToken)
    {
        var assignmentIds = items.Where(i => i.FeeAssignmentId != null).Select(i => i.FeeAssignmentId!.Value).ToList();
        var schedule = (await instalments.ListAsync(i => assignmentIds.Contains(i.FeeAssignmentId), cancellationToken).ConfigureAwait(false))
            .ToLookup(i => i.FeeAssignmentId);
        var memberIds = items.Select(i => i.MemberId).ToList();
        var people = await members.ListAsync(m => memberIds.Contains(m.Id), cancellationToken).ConfigureAwait(false);
        var cards = await names.ByMemberAsync([.. people], cancellationToken).ConfigureAwait(false);
        var due = items
            .Select(item =>
            {
                var next = item.FeeAssignmentId is { } id ? FirstOpen(schedule[id]) : null;
                return (Item: item, Amount: next?.Outstanding ?? item.FinalAmount, DueOn: next?.DueOn ?? campaign.DueDate);
            })
            .Where(n => n.Amount > 0m)
            .ToList();
        EnsureSomethingToPrint(due.Count);
        return string.Equals(campaign.PaymentChannel, FeeCampaignChannels.SwissQrBill, StringComparison.Ordinal)
            ? await SwissAsync(campaign, due, cards, cancellationToken).ConfigureAwait(false)
            : await LettersAsync(campaign, due, cards, cancellationToken).ConfigureAwait(false);
    }

    private async Task<byte[]> SwissAsync(
        AssociationFeeCampaign campaign,
        IReadOnlyList<(AssociationFeeCampaignItem Item, decimal Amount, DateOnly DueOn)> due,
        IReadOnlyDictionary<Guid, Contact> cards,
        CancellationToken cancellationToken)
    {
        var company = await jurisdiction.CompanyAsync(cancellationToken).ConfigureAwait(false);
        var creditor = SwissCreditorAddresses.From(company)
            ?? throw AssociationErrors.RuleViolation("association_finance.donation_slip_address_missing", "The address of the company is not complete.");
        var contactIds = cards.Values.Select(c => c.Id).ToList();
        var places = (await addresses.ListAsync(a => contactIds.Contains(a.ContactId), cancellationToken).ConfigureAwait(false))
            .ToLookup(a => a.ContactId);
        var parameters = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["year"] = campaign.FiscalYear.ToString(CultureInfo.InvariantCulture),
            ["campaign"] = campaign.CampaignName,
        };
        var message = await TextAsync("fee_notice_message", "Membership fee :year - :campaign", parameters, cancellationToken).ConfigureAwait(false);
        var donationMessage = await TextAsync("donation_slip_message", "Voluntary donation :year", parameters, cancellationToken).ConfigureAwait(false);
        List<(SwissQrBillRequest Request, QrCodeMatrix Modules)> slips = [];

        foreach (var (item, amount, _) in due)
        {
            var seed = item.PaymentReference ?? item.Id.ToString("N");
            var contact = cards.GetValueOrDefault(item.MemberId);
            var debtor = contact is null ? null : Debtor(contact, [.. places[contact.Id]]);
            slips.Add(Slip(company, creditor, seed, item.Id, amount, debtor, message));
            if (campaign.IncludeOpenAmountDonationSlip)
            {
                slips.Add(Slip(company, creditor, DonationSeed(seed, item.Id), item.Id, amount: null, debtor, donationMessage));
            }
        }

        return SlipPages(slips, CultureInfo.CurrentUICulture.TwoLetterISOLanguageName);
    }

    private (SwissQrBillRequest Request, QrCodeMatrix Modules) Slip(
        Tenant company,
        SwissQrBillAddress creditor,
        string seed,
        Guid itemId,
        decimal? amount,
        SwissQrBillAddress? debtor,
        string message)
    {
        var account = SwissCreditorAccounts.Derive(company, seed, itemId)
            ?? throw AssociationErrors.RuleViolation("association_finance.donation_slip_iban_missing", "The company has no Swiss IBAN.");
        var request = new SwissQrBillRequest(
            account.Iban,
            creditor,
            amount,
            "CHF",
            debtor,
            account.ReferenceType,
            account.Reference,
            SwissQrText.Clean(message, MessageMaxLength));
        return (request, encoder.Encode(QrBillRules.Payload(request, billInformation: null)));
    }

    private async Task<byte[]> LettersAsync(
        AssociationFeeCampaign campaign,
        IReadOnlyList<(AssociationFeeCampaignItem Item, decimal Amount, DateOnly DueOn)> due,
        IReadOnlyDictionary<Guid, Contact> cards,
        CancellationToken cancellationToken)
    {
        var company = await jurisdiction.CompanyAsync(cancellationToken).ConfigureAwait(false);
        var title = await TextAsync("notice_title", "Membership fee payment notice", parameters: null, cancellationToken).ConfigureAwait(false);
        var member = await TextAsync("notice_member", "Member", parameters: null, cancellationToken).ConfigureAwait(false);
        var amountLabel = await TextAsync("notice_amount", "Amount due", parameters: null, cancellationToken).ConfigureAwait(false);
        var discountLabel = await TextAsync("notice_discount", "Discount applied", parameters: null, cancellationToken).ConfigureAwait(false);
        var dueLabel = await TextAsync("notice_due", "Due date", parameters: null, cancellationToken).ConfigureAwait(false);
        var instructions = await TextAsync("notice_channel_" + campaign.PaymentChannel, "You can pay at the office or by transfer quoting your name.", parameters: null, cancellationToken).ConfigureAwait(false);
        List<string> lines = [];

        for (var index = 0; index < due.Count; index++)
        {
            var (item, amount, dueOn) = due[index];

            // The writer puts the title and a blank line above the first page only; every letter starts on a new page.
            if (index > 0)
            {
                lines.AddRange([title, string.Empty]);
            }

            var start = lines.Count;
            lines.AddRange(
            [
                company.LegalName,
                campaign.CampaignName,
                string.Empty,
                $"{member}: {cards.GetValueOrDefault(item.MemberId)?.DisplayName}",
                string.Create(CultureInfo.InvariantCulture, $"{amountLabel}: {amount:0.00} {company.DefaultCurrency}"),
                string.Create(CultureInfo.InvariantCulture, $"{dueLabel}: {dueOn:yyyy-MM-dd}"),
            ]);
            if (item.DiscountAmount > 0m)
            {
                lines.Add(string.Create(CultureInfo.InvariantCulture, $"{discountLabel}: {item.DiscountAmount:0.00} {company.DefaultCurrency}"));
            }

            lines.AddRange([string.Empty, instructions]);
            if (index < due.Count - 1)
            {
                lines.AddRange(Enumerable.Repeat(string.Empty, SimplePdfWriter.LinesPerPage - 2 - (lines.Count - start)));
            }
        }

        return SimplePdfWriter.Write(title, lines);
    }

    private async Task<string> TextAsync(string key, string fallback, IReadOnlyDictionary<string, object?>? parameters, CancellationToken cancellationToken) =>
        await translator.TranslateAsync("associations.nonprofit." + key, locale: null, parameters, cancellationToken).ConfigureAwait(false) ?? fallback;
}
