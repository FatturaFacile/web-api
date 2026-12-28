// <copyright file="GenerateCuRecordsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json.Nodes;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.WithholdingRecipients;
using MediatR;

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>Handles <see cref="GenerateCuRecordsCommand"/>; a regenerated year updates the existing records.</summary>
/// <param name="profiles">The recipients.</param>
/// <param name="settlements">The compensations.</param>
/// <param name="records">The annual records.</param>
/// <param name="views">The presenter.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class GenerateCuRecordsCommandHandler(
    IRepository<RecipientProfile> profiles,
    IRepository<RecipientSettlement> settlements,
    IRepository<CuAutonomousRecord> records,
    CuRecordViews views,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<GenerateCuRecordsCommand, IReadOnlyList<CuRecordDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<CuRecordDto>> Handle(GenerateCuRecordsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string Payload(RecipientProfile profile, IEnumerable<RecipientSettlement> rows)
    {
        var recipient = new JsonObject
        {
            ["name"] = profile.DisplayName,
            ["tax_code"] = profile.TaxCode,
            ["vat_number"] = profile.VatNumber,
            ["avs_number"] = profile.AvsNumber,
        };
        var lines = new JsonArray([.. rows.Select(PayloadLine)]);
        return new JsonObject { ["recipient"] = recipient, ["lines"] = lines }.ToJsonString();
    }

    private static JsonNode PayloadLine(RecipientSettlement settlement) => new JsonObject
    {
        ["settlement_id"] = settlement.Id,
        ["payment_date"] = settlement.PaymentDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
        ["gross"] = settlement.GrossAmount,
        ["non_taxable"] = settlement.NonTaxableAmount,
        ["withholding"] = settlement.IrpefWithholding,
        ["source_tax"] = settlement.SourceTax,
    };

    private void Fill(CuAutonomousRecord record, RecipientProfile profile, List<RecipientSettlement> rows)
    {
        var italian = string.Equals(RecipientRegimes.Jurisdiction(profile.Regime), RecipientJurisdictions.Italy, StringComparison.Ordinal);
        record.Causal = italian ? profile.CuCausal ?? rows.Select(s => s.CuCausal).FirstOrDefault(c => !string.IsNullOrEmpty(c)) : null;
        record.Currency = RecipientRegimes.Currency(profile.Regime);
        record.GrossTotal = rows.Sum(s => s.GrossAmount);
        record.NonTaxableTotal = rows.Sum(s => s.NonTaxableAmount);
        record.NonTaxableCode = rows.Select(s => s.NonTaxableCode).FirstOrDefault(c => !string.IsNullOrEmpty(c));
        record.TaxableTotal = rows.Sum(s => s.TaxableBase);
        record.WithholdingTotal = rows.Sum(s => s.IrpefWithholding);
        record.InpsWorkerTotal = rows.Sum(s => s.InpsWorker);
        record.InpsCompanyTotal = rows.Sum(s => s.InpsCompany);
        record.EnasarcoTotal = rows.Sum(s => s.EnasarcoAgent);
        record.AvsTotal = rows.Sum(s => s.AvsEmployee + s.AvsEmployer);
        record.SourceTaxTotal = rows.Sum(s => s.SourceTax);
        record.SettlementCount = rows.Count;
        record.GeneratedAt = clock.UtcNow;
        record.Payload = Payload(profile, rows);
    }

    private async Task<IReadOnlyList<CuRecordDto>> HandleCoreAsync(GenerateCuRecordsCommand request, CancellationToken cancellationToken)
    {
        var year = request.TaxYear!.Value;
        var only = request.RecipientProfileId;
        if (only is { } wanted && await profiles.GetByIdAsync(wanted, cancellationToken).ConfigureAwait(false) is null)
        {
            throw RequestValidationException.ForField("recipient_profile_id", "The selected recipient profile id is invalid.");
        }

        var posted = await settlements.ListAsync(
            s => s.TaxYear == year && s.Status == RecipientSettlementStatuses.Posted && (only == null || s.RecipientProfileId == only),
            cancellationToken).ConfigureAwait(false);
        var ids = posted.Select(s => s.RecipientProfileId).Distinct().ToList();
        var owners = await profiles.ListAsync(p => ids.Contains(p.Id), cancellationToken).ConfigureAwait(false);
        var existing = await records.ListAsync(r => r.TaxYear == year && ids.Contains(r.RecipientProfileId), cancellationToken).ConfigureAwait(false);

        var generated = new List<CuAutonomousRecord>();
        foreach (var profile in owners)
        {
            var type = string.Equals(RecipientRegimes.Jurisdiction(profile.Regime), RecipientJurisdictions.Italy, StringComparison.Ordinal)
                ? CuReturnTypes.Cu
                : CuReturnTypes.AvsQst;
            var record = existing.FirstOrDefault(r => r.RecipientProfileId == profile.Id && string.Equals(r.ReturnType, type, StringComparison.Ordinal));
            var isNew = record is null;
            record ??= new CuAutonomousRecord { RecipientProfileId = profile.Id, TaxYear = year, ReturnType = type };
            Fill(record, profile, [.. posted.Where(s => s.RecipientProfileId == profile.Id).OrderBy(s => s.PaymentDate).ThenBy(s => s.Id)]);
            if (isNew)
            {
                await records.AddAsync(record, cancellationToken).ConfigureAwait(false);
            }
            else
            {
                records.Update(record);
            }

            generated.Add(record);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var presented = await views.PresentAsync(generated, cancellationToken).ConfigureAwait(false);
        return [.. presented.Select(p => p.Record)];
    }
}
