// <copyright file="GetCrmDuplicatesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Leads;

/// <summary>Handles <see cref="GetCrmDuplicatesQuery"/>.</summary>
/// <param name="candidates">The candidates.</param>
/// <param name="leads">The leads.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="executor">The query executor.</param>
public sealed class GetCrmDuplicatesQueryHandler(
    IRepository<CrmLeadDuplicateCandidate> candidates,
    IRepository<CrmLead> leads,
    IRepository<Contact> contacts,
    CrmDuplicatePresenter presenter,
    IQueryExecutor executor)
    : IRequestHandler<GetCrmDuplicatesQuery, CrmDuplicatesDto>
{
    private const int PerPage = 25;
    private const int ScanLimit = 2000;

    /// <inheritdoc/>
    public Task<CrmDuplicatesDto> Handle(GetCrmDuplicatesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static List<CrmDuplicateGroupDto> Groups(IReadOnlyList<CrmDuplicateRecordDto> records)
    {
        var keys = new (string Name, Func<CrmDuplicateRecordDto, string?> Read)[]
        {
            ("vat_number", r => CrmLeadNormalizer.Vat(r.VatNumber)),
            ("fiscal_code", r => string.IsNullOrWhiteSpace(r.FiscalCode) ? null : r.FiscalCode.Trim().ToUpperInvariant()),
            ("email", r => CrmLeadNormalizer.Email(r.Email)),
            ("phone", r => CrmLeadNormalizer.Phone(r.Phone, country: null)),
        };
        return
        [
            .. keys.SelectMany(key => records
                .Where(r => key.Read(r) is not null)
                .GroupBy(r => key.Read(r), StringComparer.Ordinal)
                .Where(g => g.Skip(1).Any())
                .Select(g => new CrmDuplicateGroupDto(key.Name, [.. g]))),
        ];
    }

    private async Task<CrmDuplicatesDto> HandleCoreAsync(GetCrmDuplicatesQuery request, CancellationToken cancellationToken)
    {
        var lookup = request.VatNumber is not null || request.FiscalCode is not null || request.Email is not null || request.Phone is not null;
        var filtered = request.Status is not null || request.LeadId is not null || request.MatchType is not null;
        var review = filtered
            || (request.Entity is null && !lookup && await executor.CountAsync(candidates.Query(), cancellationToken).ConfigureAwait(false) > 0);
        if (review)
        {
            return new CrmDuplicatesDto { Candidates = await PageAsync(request, cancellationToken).ConfigureAwait(false) };
        }

        var ofLeads = string.Equals(request.Entity, "leads", StringComparison.Ordinal);
        var records = await RecordsAsync(ofLeads, cancellationToken).ConfigureAwait(false);
        if (!lookup)
        {
            return new CrmDuplicatesDto { Entity = ofLeads ? "leads" : "contacts", Mode = "groups", Groups = Groups(records) };
        }

        var vats = CrmLeadNormalizer.VatVariants(request.VatNumber);
        var email = CrmLeadNormalizer.Email(request.Email);
        var phone = CrmLeadNormalizer.Phone(request.Phone, country: null);
        var fiscal = request.FiscalCode?.Trim();
        var matches = new List<CrmDuplicateGroupDto>();
        Add("vat_number", r => CrmLeadNormalizer.Vat(r.VatNumber) is { } vat && vats.Contains(vat, StringComparer.Ordinal));
        Add("fiscal_code", r => !string.IsNullOrEmpty(fiscal) && string.Equals(r.FiscalCode, fiscal, StringComparison.OrdinalIgnoreCase));
        Add("email", r => email is not null && string.Equals(CrmLeadNormalizer.Email(r.Email), email, StringComparison.Ordinal));
        Add("phone", r => phone is not null && string.Equals(CrmLeadNormalizer.Phone(r.Phone, country: null), phone, StringComparison.Ordinal));
        return new CrmDuplicatesDto { Entity = ofLeads ? "leads" : "contacts", Mode = "matches", Groups = matches };

        void Add(string name, Func<CrmDuplicateRecordDto, bool> test) =>
            matches.AddRange(records.Where(test).Select(r => new CrmDuplicateGroupDto(name, [r])));
    }

    private async Task<List<CrmDuplicateRecordDto>> RecordsAsync(bool ofLeads, CancellationToken cancellationToken)
    {
        if (ofLeads)
        {
            var captured = await executor.ToListAsync(leads.Query().Where(l => l.MergedIntoLeadId == null).OrderByDescending(l => l.CreatedAt).Take(ScanLimit), cancellationToken).ConfigureAwait(false);
            return [.. captured.Select(l => new CrmDuplicateRecordDto(l.Id, l.CompanyName ?? $"{l.FirstName} {l.LastName}".Trim(), l.Email, l.Phone, l.VatNumber, FiscalCode: null))];
        }

        var people = await executor.ToListAsync(contacts.Query().OrderByDescending(c => c.CreatedAt).Take(ScanLimit), cancellationToken).ConfigureAwait(false);
        return [.. people.Select(c => new CrmDuplicateRecordDto(c.Id, c.CompanyName ?? $"{c.FirstName} {c.LastName}".Trim(), c.Email, c.Phone, c.VatNumber, c.FiscalCode))];
    }

    private async Task<GridPagedResult<CrmDuplicateCandidateDto>> PageAsync(GetCrmDuplicatesQuery request, CancellationToken cancellationToken)
    {
        var status = request.Status ?? "pending";
        var query = candidates.Query().Where(c => c.Status == status);
        if (request.LeadId is { } leadId)
        {
            query = query.Where(c => c.LeadId == leadId);
        }

        if (!string.IsNullOrEmpty(request.MatchType))
        {
            query = query.Where(c => c.MatchType == request.MatchType);
        }

        var page = Math.Max(1, request.Page ?? 1);
        var total = await executor.CountAsync(query, cancellationToken).ConfigureAwait(false);
        var rows = await executor.ToListAsync(
            query.OrderByDescending(c => c.CreatedAt).ThenBy(c => c.Id).Skip((page - 1) * PerPage).Take(PerPage),
            cancellationToken).ConfigureAwait(false);
        var items = await presenter.PresentAsync(rows, cancellationToken).ConfigureAwait(false);
        return new GridPagedResult<CrmDuplicateCandidateDto>([.. items], total, page, PerPage);
    }
}
