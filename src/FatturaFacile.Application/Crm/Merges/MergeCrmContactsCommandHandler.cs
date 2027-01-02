// <copyright file="MergeCrmContactsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Crm.Common;
using FatturaFacile.Application.Crm.Consents;
using FatturaFacile.Application.Crm.Leads;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Merges;

/// <summary>Handles <see cref="MergeCrmContactsCommand"/>.</summary>
/// <param name="contacts">The contacts.</param>
/// <param name="merges">The merges.</param>
/// <param name="moves">The references of the other modules.</param>
/// <param name="consents">The consent register.</param>
/// <param name="references">The references.</param>
/// <param name="audit">The audit ledger of the CRM.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class MergeCrmContactsCommandHandler(
    IRepository<Contact> contacts,
    IRepository<CrmContactMerge> merges,
    ICrmContactReferences moves,
    CrmConsentService consents,
    CrmReferences references,
    CrmLeadAudit audit,
    IUnitOfWork unitOfWork)
    : IRequestHandler<MergeCrmContactsCommand, CrmContactMergeDto>
{
    /// <inheritdoc/>
    public Task<CrmContactMergeDto> Handle(MergeCrmContactsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static Dictionary<string, string?> Snapshot(Contact contact) => new(StringComparer.Ordinal)
    {
        ["type"] = contact.Type,
        ["country"] = contact.Country,
        ["legal_type"] = contact.LegalType,
        ["company_name"] = contact.CompanyName,
        ["first_name"] = contact.FirstName,
        ["last_name"] = contact.LastName,
        ["email"] = contact.Email,
        ["phone"] = contact.Phone,
        ["vat_number"] = contact.VatNumber,
        ["fiscal_code"] = contact.FiscalCode,
        ["uid_number"] = contact.UidNumber,
        ["eori_number"] = contact.EoriNumber,
        ["sdi_code"] = contact.SdiCode,
        ["pec"] = contact.Pec,
        ["iban"] = contact.Iban,
        ["qr_iban"] = contact.QrIban,
    };

    private static List<string> Fill(Contact survivor, Contact merged)
    {
        var filled = new List<string>();
        string? Take(string field, string? own, string? other)
        {
            if (string.IsNullOrWhiteSpace(own) && !string.IsNullOrWhiteSpace(other))
            {
                filled.Add(field);
                return other;
            }

            return own;
        }

        survivor.SetLegalProfile(
            survivor.LegalType ?? merged.LegalType,
            Take("company_name", survivor.CompanyName, merged.CompanyName),
            Take("first_name", survivor.FirstName, merged.FirstName),
            Take("last_name", survivor.LastName, merged.LastName));
        survivor.SetChannels(Take("email", survivor.Email, merged.Email), Take("phone", survivor.Phone, merged.Phone));
        survivor.SetFiscalIdentifiers(
            Take("vat_number", survivor.VatNumber, merged.VatNumber),
            Take("fiscal_code", survivor.FiscalCode, merged.FiscalCode),
            Take("uid_number", survivor.UidNumber, merged.UidNumber),
            survivor.EoriNumber ?? merged.EoriNumber);
        survivor.SetInvoicing(Take("sdi_code", survivor.SdiCode, merged.SdiCode), Take("pec", survivor.Pec, merged.Pec), survivor.DefaultIncoterm);
        survivor.SetBanking(Take("iban", survivor.Iban, merged.Iban), Take("qr_iban", survivor.QrIban, merged.QrIban));
        return filled;
    }

    private async Task<CrmContactMergeDto> HandleCoreAsync(MergeCrmContactsCommand request, CancellationToken cancellationToken)
    {
        // One transaction: the consent carried over, the references moved, the deletion and the record stand or fall together.
        var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);
        await using (transaction.ConfigureAwait(false))
        {
            var merge = await MergeAsync(request, cancellationToken).ConfigureAwait(false);
            await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);
            return merge;
        }
    }

    private async Task<CrmContactMergeDto> MergeAsync(MergeCrmContactsCommand request, CancellationToken cancellationToken)
    {
        // A merged or deleted contact is soft deleted, so neither side can be one.
        var survivor = await contacts.GetByIdAsync(request.SurvivorId!.Value, cancellationToken).ConfigureAwait(false)
            ?? throw CrmReferences.Unknown("survivor_id");
        var merged = await contacts.GetByIdAsync(request.MergedId!.Value, cancellationToken).ConfigureAwait(false)
            ?? throw CrmReferences.Unknown("merged_id");
        var snapshot = Snapshot(merged);
        await consents.CarryOverAsync(merged.Id, fromLeadId: null, survivor.Id, toLeadId: null, "contact_merge", cancellationToken).ConfigureAwait(false);
        var moved = await moves.MoveAsync(merged.Id, survivor.Id, cancellationToken).ConfigureAwait(false);

        // The merged contact goes first: values it holds may be covered by unique indexes.
        contacts.Remove(merged);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var filled = new List<string>();
        if (request.FillMissing != false)
        {
            filled = Fill(survivor, merged);
            contacts.Update(survivor);
        }

        var merge = new CrmContactMerge
        {
            SurvivorContactId = survivor.Id,
            MergedContactId = merged.Id,
            Repointed = JsonSerializer.Serialize(moved.Repointed),
            Retained = JsonSerializer.Serialize(moved.Retained),
            FilledFields = JsonSerializer.Serialize(filled),
            MergedSnapshot = JsonSerializer.Serialize(snapshot),
            MergedByUserId = references.ActorId,
        };
        await merges.AddAsync(merge, cancellationToken).ConfigureAwait(false);

        // Identifiers and counts only: the ledger cannot be edited, so it holds no personal data of the merged contact.
        var details = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["merged_contact_id"] = merged.Id,
            ["repointed"] = moved.Repointed,
            ["retained"] = moved.Retained,
            ["filled_fields"] = filled,
        };
        await audit.RecordAsync("CONTACTS_MERGED", "Contact", survivor.Id, details, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return CrmContactMergeDto.From(merge);
    }
}
