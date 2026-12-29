// <copyright file="ExportMembersCsvQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Common.Export;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Members;

/// <summary>Handles <see cref="ExportMembersCsvQuery"/>.</summary>
/// <remarks>The columns are those the registry import accepts.</remarks>
/// <param name="gate">The capabilities.</param>
/// <param name="queries">The registry filter.</param>
/// <param name="members">The people.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="assignments">The registry types held.</param>
/// <param name="protector">The field protection.</param>
/// <param name="registryTypes">The registry types.</param>
public sealed class ExportMembersCsvQueryHandler(
    AssociationCapabilityGate gate,
    MemberQueries queries,
    IRepository<AssociationMember> members,
    IRepository<Contact> contacts,
    IRepository<AssociationRegistryAssignment> assignments,
    ISecretProtector protector,
    IRepository<AssociationRegistryType> registryTypes)
    : IRequestHandler<ExportMembersCsvQuery, AssociationFileDto>
{
    /// <inheritdoc/>
    public Task<AssociationFileDto> Handle(ExportMembersCsvQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AssociationFileDto> HandleCoreAsync(ExportMembersCsvQuery request, CancellationToken cancellationToken)
    {
        await gate.RequireManageAsync(cancellationToken).ConfigureAwait(false);
        var matching = queries.Filtered(request.Filter).Select(m => m.Id);
        var people = await members.ListAsync(m => matching.Contains(m.Id), cancellationToken).ConfigureAwait(false);
        var cards = (await contacts.ListAsync(c => members.Query().Any(m => m.ContactId == c.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Id);
        var held = (await assignments.ListAsync(a => matching.Contains(a.MemberId), cancellationToken).ConfigureAwait(false))
            .GroupBy(a => a.MemberId)
            .ToDictionary(g => g.Key, g => g.OrderBy(a => a.ValidFrom).Last().RegistryTypeId);
        var codes = (await registryTypes.ListAsync(_ => true, cancellationToken).ConfigureAwait(false)).ToDictionary(t => t.Id, t => t.Code);
        var csv = new CsvBuilder();
        csv.Row("first_name", "last_name", "email", "phone", "tax_code", "birth_date", "birth_place", "gender", "registry_type");
        foreach (var member in people.OrderBy(m => m.Id))
        {
            var card = cards.GetValueOrDefault(member.ContactId);
            var code = held.TryGetValue(member.Id, out var typeId) ? codes.GetValueOrDefault(typeId) : null;
            string?[] cells = [card?.FirstName, card?.LastName, card?.Email, card?.Phone, protector.Reveal(member.TaxCodeProtected), protector.Reveal(member.BirthDateProtected), protector.Reveal(member.BirthPlaceProtected), protector.Reveal(member.GenderProtected), code];
            csv.Row([.. cells.Select(object? (cell) => LedgerAccountsExporter.Neutralize(cell))]);
        }

        byte[] content = [.. Encoding.UTF8.GetPreamble(), .. Encoding.UTF8.GetBytes(csv.ToString())];
        return new AssociationFileDto(content, "text/csv; charset=utf-8", "registry.csv");
    }
}
