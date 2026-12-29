// <copyright file="EntityMatcher.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CertifiedMail;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>
/// Finds the records a new message is about: the contact by tax identifier, address or IBAN, the employee by the work
/// address and the project by the case reference.
/// </summary>
/// <param name="contacts">The contacts.</param>
/// <param name="employees">The employees.</param>
/// <param name="projects">The projects.</param>
public sealed class EntityMatcher(IRepository<Contact> contacts, IRepository<Employee> employees, IRepository<PrjProject> projects)
{
    /// <summary>Sets the links of a message.</summary>
    /// <param name="message">The message.</param>
    /// <param name="analysis">The reading.</param>
    /// <param name="addresses">Sender and recipient addresses, lower case.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task MatchAsync(CertifiedMessage message, LegalActAnalysis analysis, IReadOnlyList<string> addresses, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(message);
        ArgumentNullException.ThrowIfNull(analysis);
        ArgumentNullException.ThrowIfNull(addresses);
        return MatchCoreAsync(message, analysis, addresses, cancellationToken);
    }

    /// <summary>The spellings under which the identifiers are usually stored.</summary>
    /// <param name="taxIds">The identifiers.</param>
    /// <returns>The spellings.</returns>
    private static List<string> Variants(IReadOnlyList<string> taxIds)
    {
        var variants = new HashSet<string>(StringComparer.Ordinal);
        foreach (var id in taxIds)
        {
            var compact = new string([.. id.ToUpperInvariant().Where(char.IsAsciiLetterOrDigit)]);
            _ = variants.Add(id);
            _ = variants.Add(compact);
            if (compact.StartsWith("IT", StringComparison.Ordinal) && compact.Length == 13)
            {
                _ = variants.Add(compact[2..]);
            }

            if (compact.StartsWith("CHE", StringComparison.Ordinal) && compact.Length == 12)
            {
                var formatted = $"CHE-{compact[3..6]}.{compact[6..9]}.{compact[9..]}";
                variants.UnionWith([formatted, formatted + " MWST", formatted + " TVA", formatted + " IVA", compact[3..]]);
            }
        }

        return [.. variants];
    }

    private async Task<Contact?> ContactAsync(LegalActAnalysis analysis, List<string> addresses, CancellationToken cancellationToken)
    {
        var variants = Variants(analysis.TaxIds);
        IReadOnlyList<Contact> found = [];
        if (variants.Count > 0)
        {
            found = await contacts.ListAsync(
                c => variants.Contains(c.VatNumber!) || variants.Contains(c.FiscalCode!) || variants.Contains(c.UidNumber!),
                cancellationToken).ConfigureAwait(false);
        }

        if (found.Count == 0 && addresses.Count > 0)
        {
#pragma warning disable CA1304, CA1311, MA0011 // Translated to SQL.
            found = await contacts.ListAsync(
                c => addresses.Contains(c.Pec!.ToLower()) || addresses.Contains(c.Email!.ToLower()),
                cancellationToken).ConfigureAwait(false);
#pragma warning restore CA1304, CA1311, MA0011
        }

        if (found.Count == 0 && analysis.Ibans.Count > 0)
        {
            var ibans = analysis.Ibans;
            found = await contacts.ListAsync(c => ibans.Contains(c.Iban!) || ibans.Contains(c.QrIban!), cancellationToken).ConfigureAwait(false);
        }

        return found.Count == 0 ? null : found[0];
    }

    private async Task MatchCoreAsync(CertifiedMessage message, LegalActAnalysis analysis, IReadOnlyList<string> addresses, CancellationToken cancellationToken)
    {
        var lower = addresses.Where(a => a.Length > 0).Distinct(StringComparer.Ordinal).ToList();
        var contact = await ContactAsync(analysis, lower, cancellationToken).ConfigureAwait(false);
        if (contact is not null)
        {
            if (contact.Type.Contains(CertifiedMailVocabulary.Supplier, StringComparison.OrdinalIgnoreCase))
            {
                message.SupplierId = contact.Id;
            }
            else
            {
                message.CustomerId = contact.Id;
            }
        }

        if (analysis.CaseReference is { } reference)
        {
            var found = await projects.ListAsync(p => p.ProjectNumber == reference, cancellationToken).ConfigureAwait(false);
            if (found.Count > 0)
            {
                message.ProjectId = found[0].Id;
                message.CustomerId ??= found[0].ContactId == Guid.Empty ? null : found[0].ContactId;
            }
        }

        if (lower.Count > 0)
        {
#pragma warning disable CA1304, CA1311, MA0011 // Translated to SQL.
            var staff = await employees.ListAsync(
                e => lower.Contains(e.WorkEmail.ToLower()) || lower.Contains(e.PersonalEmail!.ToLower()),
                cancellationToken).ConfigureAwait(false);
#pragma warning restore CA1304, CA1311, MA0011
            message.EmployeeId = staff.Count == 0 ? null : staff[0].Id;
        }

        if (message.CustomerId is not null || message.SupplierId is not null || message.EmployeeId is not null || message.ProjectId is not null)
        {
            message.LinkMethod = "auto";
        }
    }
}
