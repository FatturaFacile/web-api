// <copyright file="BuildItalianVatCuCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.ItalianVat;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ItalianVat.Cu;

/// <summary>
/// Handles <see cref="BuildItalianVatCuCommand"/>: the register lines are taken by payment date (cash principle).
/// </summary>
/// <param name="lines">The withholding register lines.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="certifications">The certifications.</param>
/// <param name="reader">The reader.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class BuildItalianVatCuCommandHandler(
    IRepository<WithholdingSettlementLine> lines,
    IRepository<Contact> contacts,
    IRepository<ItalianVatCuCertification> certifications,
    ItalianVatCuReader reader,
    IUnitOfWork unitOfWork) : IRequestHandler<BuildItalianVatCuCommand, IReadOnlyList<ItalianVatCuDto>>
{
    private const string Italy = "IT";

    /// <inheritdoc />
    public Task<IReadOnlyList<ItalianVatCuDto>> Handle(BuildItalianVatCuCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Year, cancellationToken);
    }

    private static ItalianVatCuRecipient Recipient(Contact? contact)
    {
        var taxCode = (contact?.FiscalCode ?? string.Empty).Trim().ToUpperInvariant();
        var vat = (contact?.VatNumber ?? string.Empty).Trim();
        if (vat.StartsWith(Italy, StringComparison.OrdinalIgnoreCase))
        {
            vat = vat[Italy.Length..];
        }

        var name = !string.IsNullOrEmpty(contact?.CompanyName) ? contact.CompanyName : $"{contact?.LastName} {contact?.FirstName}".Trim();
        return new ItalianVatCuRecipient(
            name,
            taxCode.Length == 0 ? null : taxCode,
            vat.Length == 0 ? null : vat,
            taxCode.Length == ItalianVatCuCertification.IdentifierMaxLength ? ItalianVatCuRecipient.Natural : ItalianVatCuRecipient.Legal);
    }

    private async Task<IReadOnlyList<ItalianVatCuDto>> HandleCoreAsync(int year, CancellationToken cancellationToken)
    {
        var first = new DateOnly(year, 1, 1);
        var last = new DateOnly(year, 12, 31);
        var paid = await lines.ListAsync(l => l.PaidAt >= first && l.PaidAt <= last, cancellationToken).ConfigureAwait(false);
        var groups = paid
            .GroupBy(l => (l.SupplierId, Reason: string.IsNullOrEmpty(l.Reason) ? ItalianVatCuRules.DefaultReason : l.Reason.ToUpperInvariant()))
            .ToList();
        var supplierIds = groups.Select(g => g.Key.SupplierId).Distinct().ToList();
        var recipients = (await contacts.ListAsync(c => supplierIds.Contains(c.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Id);
        var existing = (await certifications.ListAsync(c => c.Year == year, cancellationToken).ConfigureAwait(false))
            .ToDictionary(c => (c.SupplierId, Reason: c.ReasonCode));

        foreach (var group in groups)
        {
            var found = existing.GetValueOrDefault(group.Key);
            if (found?.IsIssued == true)
            {
                continue;
            }

            var content = new ItalianVatCuContent(Recipient(recipients.GetValueOrDefault(group.Key.SupplierId)), group.Key.Reason, ItalianVatCuFigures.From(group));
            var issues = ItalianVatCuRules.Validate(content);
            var certification = found ?? new ItalianVatCuCertification(year, group.Key.SupplierId, group.Key.Reason);
            certification.Rebuild(content, issues.Count == 0, ItalianVatJson.Write(issues));
            if (found is null)
            {
                await certifications.AddAsync(certification, cancellationToken).ConfigureAwait(false);
            }
            else
            {
                certifications.Update(certification);
            }
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var rows = await reader.ListAsync(year, cancellationToken).ConfigureAwait(false);
        return [.. rows.Select(ItalianVatCuDto.From)];
    }
}
