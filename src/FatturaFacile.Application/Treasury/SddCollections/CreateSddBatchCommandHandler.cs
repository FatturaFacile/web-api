// <copyright file="CreateSddBatchCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Treasury.Common;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.SddCollections;

/// <summary>Handles <see cref="CreateSddBatchCommand"/>.</summary>
/// <param name="reader">The candidate reader.</param>
/// <param name="bankAccounts">The bank accounts.</param>
/// <param name="tenants">The tenants.</param>
/// <param name="tenantProvider">The current tenant.</param>
/// <param name="batches">The batches.</param>
/// <param name="items">The debits.</param>
/// <param name="store">The batch store.</param>
/// <param name="translator">The translations.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed partial class CreateSddBatchCommandHandler(
    SddCandidateReader reader,
    IRepository<BankAccount> bankAccounts,
    IRepository<Tenant> tenants,
    ITenantProvider tenantProvider,
    IRepository<SddCollectionBatch> batches,
    IRepository<SddCollectionItem> items,
    SddBatchStore store,
    ITranslator translator,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CreateSddBatchCommand, SddCollectionBatchDto>
{
    private const int RemittanceMaxLength = 140;

    [GeneratedRegex("^[A-Z]{2}[0-9]{2}[A-Z0-9]{3}[A-Z0-9]{1,28}$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex CreditorId { get; }

    /// <inheritdoc/>
    public Task<SddCollectionBatchDto> Handle(CreateSddBatchCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static JsonElement? Child(JsonElement parent, string name) =>
        parent.ValueKind == JsonValueKind.Object && parent.TryGetProperty(name, out var child) ? child : null;

    private static string? PreferredCreditorId(Tenant? tenant)
    {
        if (tenant is null || !tenant.Preferences().TryGetValue("banking", out var banking))
        {
            return null;
        }

        var value = Child(banking, "sdd") is { } sdd ? Child(sdd, "creditor_identifier") : null;
        return value is { ValueKind: JsonValueKind.String } text ? text.GetString() : null;
    }

    private async Task<SddCollectionBatchDto> HandleCoreAsync(CreateSddBatchCommand request, CancellationToken cancellationToken)
    {
        var date = request.CollectionDate.Value!.Value;
        SddCollectionDates.Require(date, DateOnly.FromDateTime(clock.UtcNow));
        var accountId = request.BankAccountId.Value!.Value;
        var account = await bankAccounts.GetByIdAsync(accountId, cancellationToken).ConfigureAwait(false)
            ?? throw TreasuryErrors.BankAccountNotFound();
        if (!account.IsActive)
        {
            throw TreasuryErrors.BankAccountInactive();
        }

        if (!string.Equals(account.Currency, "EUR", StringComparison.Ordinal))
        {
            throw SddCollectionErrors.AccountNotEuro();
        }

        var tenant = tenantProvider.TenantId is { } id ? await tenants.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;
        var creditor = (request.CreditorIdentifier.Value ?? PreferredCreditorId(tenant) ?? string.Empty).Trim().ToUpperInvariant();
        if (!CreditorId.IsMatch(creditor))
        {
            throw SddCollectionErrors.CreditorIdInvalid();
        }

        var waived = request.WaivePrenotification.Value ?? false;
        var selected = await SelectAsync(request, date, waived, cancellationToken).ConfigureAwait(false);
        var batch = new SddCollectionBatch
        {
            BankAccountId = account.Id,
            BatchReference = string.Create(CultureInfo.InvariantCulture, $"SDD-{date:yyyyMMdd}-{SddIdentifiers.Random(6)}"),
            Scheme = request.Scheme.Value!,
            CollectionDate = date,
            CreditorIdentifier = creditor,
            CbiCuc = request.CbiCuc.Value?.ToUpperInvariant(),
            ItemsCount = selected.Count,
            TotalAmount = selected.Sum(c => c.Item.OpenAmount),
            PrenotificationWaived = waived,
        };
        await batches.AddAsync(batch, cancellationToken).ConfigureAwait(false);
        foreach (var candidate in selected)
        {
            await items.AddAsync(await DebitAsync(batch, candidate, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await store.PresentAsync(batch, cancellationToken).ConfigureAwait(false);
    }

    private async Task<List<SddCandidate>> SelectAsync(CreateSddBatchCommand request, DateOnly date, bool waived, CancellationToken cancellationToken)
    {
        var rows = await reader.ReadAsync(date, request.Scheme.Value!, customerId: null, cancellationToken).ConfigureAwait(false);
        var byId = rows.ToDictionary(r => r.Item.Id);
        var ids = request.ReceivableItemIds.Value!;
        var selected = new List<SddCandidate>(ids.Count);
        for (var index = 0; index < ids.Count; index++)
        {
            var field = string.Create(CultureInfo.InvariantCulture, $"receivable_item_ids.{index}");
            if (!byId.TryGetValue(Guid.Parse(ids[index]), out var row))
            {
                throw SddCollectionErrors.NotCollectable(field);
            }

            if (!waived && !row.NoticeValid)
            {
                throw SddCollectionErrors.NoticeMissing(field, row.Item.DocumentNumber ?? string.Empty);
            }

            selected.Add(row);
        }

        return selected;
    }

    private async Task<SddCollectionItem> DebitAsync(SddCollectionBatch batch, SddCandidate candidate, CancellationToken cancellationToken)
    {
        var document = candidate.Item.DocumentNumber ?? string.Empty;
        var parameters = new Dictionary<string, object?>(StringComparer.Ordinal) { ["document"] = document };
        var remittance = (await translator.TranslateAsync("treasury.sdd.remittance", locale: null, parameters, cancellationToken).ConfigureAwait(false) ?? document).Trim();
        return new SddCollectionItem
        {
            BatchId = batch.Id,
            MandateId = candidate.Mandate.Id,
            ReceivableItemId = candidate.Item.Id,
            PreNotificationId = candidate.Notice?.Id,
            Amount = candidate.Item.OpenAmount,
            SequenceType = candidate.Mandate.NextSequenceType,
            EndToEndId = "E2E" + SddIdentifiers.Random(20),
            RemittanceInfo = remittance.Length <= RemittanceMaxLength ? remittance : remittance[..RemittanceMaxLength],
        };
    }
}
