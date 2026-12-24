// <copyright file="GenerateTaxSwissPain001CommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Banking.Iso20022;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.TaxPayments;
using MediatR;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>
/// Handles <see cref="GenerateTaxSwissPain001Command"/> (Laravel "SwissPain001Service"): the open amount of every installment whose QR-bill
/// was read, with the QR or creditor reference in the structured remittance information.
/// </summary>
/// <param name="store">The plans.</param>
/// <param name="exports">The payment orders.</param>
/// <param name="profiles">The fiscal profile.</param>
/// <param name="translator">The translator.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="time">The clock.</param>
public sealed class GenerateTaxSwissPain001CommandHandler(
    TaxSwissSchedules store,
    IRepository<TaxPain001Export> exports,
    TaxpayerProfiles profiles,
    ITranslator translator,
    IUnitOfWork unitOfWork,
    IMapper mapper,
    TimeProvider time)
    : IRequestHandler<GenerateTaxSwissPain001Command, TaxPain001ExportDto>
{
    /// <inheritdoc/>
    public Task<TaxPain001ExportDto> Handle(GenerateTaxSwissPain001Command request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TaxPain001ExportDto> HandleCoreAsync(GenerateTaxSwissPain001Command request, CancellationToken cancellationToken)
    {
        var schedule = await store.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var profile = await profiles.CurrentAsync(cancellationToken).ConfigureAwait(false);
        if (profile.DebtorIban is null || profile.TaxpayerName is null)
        {
            throw TaxPaymentErrors.PainNoDebtor();
        }

        var rows = await store.InstallmentsAsync(schedule.Id, cancellationToken).ConfigureAwait(false);
        var ids = request.InstallmentIds;
        var payments = new List<Pain001Payment>();
        var paid = new List<Guid>();
        var currencies = new HashSet<string>(StringComparer.Ordinal);
        var authority = await TextAsync("TAXPAY.V.authority." + schedule.AuthorityLevel, cancellationToken).ConfigureAwait(false);
        var template = await TextAsync("TAXPAY.DOC.PAIN_REMITTANCE", cancellationToken).ConfigureAwait(false);
        foreach (var item in rows.Where(i => !string.Equals(i.Status, TaxInstallmentStatuses.Paid, StringComparison.Ordinal) && (ids is null || ids.Contains(i.Id))))
        {
            if (item.QrBillIban is null)
            {
                if (ids is not null)
                {
                    throw TaxPaymentErrors.PainReferenceMissing(item.InstallmentNumber);
                }

                continue;
            }

            var open = item.BilledAmount - item.PaidAmount;
            if (open <= 0m)
            {
                continue;
            }

            var number = item.InstallmentNumber.ToString(CultureInfo.InvariantCulture);
            var remittance = template
                .Replace("{authority}", authority, StringComparison.Ordinal)
                .Replace("{year}", schedule.TaxYear.ToString(CultureInfo.InvariantCulture), StringComparison.Ordinal)
                .Replace("{number}", number, StringComparison.Ordinal);
            var endToEnd = string.Create(CultureInfo.InvariantCulture, $"TAX{schedule.TaxYear}-{number}-{item.Id.ToString("N")[^8..]}");
            payments.Add(new Pain001Payment(endToEnd, item.QrBillCreditorName ?? string.Empty, item.QrBillIban, open, remittance)
            {
                Reference = item.QrBillReference,
                ReferenceType = item.QrBillReferenceType,
            });
            paid.Add(item.Id);
            _ = currencies.Add(item.QrBillCurrency ?? "CHF");
        }

        if (payments.Count == 0)
        {
            throw TaxPaymentErrors.PainNoInstallments();
        }

        if (currencies.Count > 1)
        {
            throw TaxPaymentErrors.PainMixedCurrencies();
        }

        var now = time.GetUtcNow().UtcDateTime;
        var version = request.Version ?? Pain001Builder.Version09;
        var messageId = "TAX" + now.ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture) + schedule.Id.ToString("N")[^8..];
        var xml = Pain001Builder.Build(new Pain001Document(
            messageId,
            now,
            version,
            Pain001Builder.SchemeCh,
            profile.TaxpayerName,
            profile.DebtorIban,
            currencies.First(),
            request.ExecutionDate ?? DateOnly.FromDateTime(now).AddDays(1),
            payments));
        var export = new TaxPain001Export
        {
            ScheduleId = schedule.Id,
            MessageId = messageId,
            SchemaVersion = "pain.001.001." + version,
            TransactionsCount = payments.Count,
            ControlSum = payments.Sum(p => p.Amount),
            InstallmentIds = JsonSerializer.Serialize(paid),
            XmlContent = xml,
            XmlHash = Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(xml))),
        };
        await exports.AddAsync(export, cancellationToken).ConfigureAwait(false);
        schedule.LastPain001ExportId = export.Id;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<TaxPain001ExportDto>(export);
    }

    private async Task<string> TextAsync(string key, CancellationToken cancellationToken) =>
        await translator.TranslateAsync(key, locale: null, parameters: null, cancellationToken).ConfigureAwait(false) ?? key;
}
