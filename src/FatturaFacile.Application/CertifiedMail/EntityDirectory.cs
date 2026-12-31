// <copyright file="EntityDirectory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.CertifiedMail;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>
/// The ERP records a message can be linked to: customers, suppliers, employees and projects. Legal cases have no
/// register on this platform yet, so none is found.
/// </summary>
/// <param name="contacts">The contacts.</param>
/// <param name="employees">The employees.</param>
/// <param name="projects">The projects.</param>
/// <param name="executor">The query executor.</param>
public sealed class EntityDirectory(
    IRepository<Contact> contacts,
    IRepository<Employee> employees,
    IRepository<PrjProject> projects,
    IQueryExecutor executor)
{
    private const int SearchLimit = 20;

    /// <summary>The labels of the records, by identifier.</summary>
    /// <param name="type">The record type.</param>
    /// <param name="ids">The identifiers.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The labels of the records that exist.</returns>
    public Task<IReadOnlyDictionary<Guid, string>> LabelsAsync(string type, IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(ids);
        return LabelsCoreAsync(type, ids, cancellationToken);
    }

    /// <summary>Searches the records of the entity picker.</summary>
    /// <param name="type">The record type.</param>
    /// <param name="term">The text, may be empty.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>At most twenty records.</returns>
    public Task<IReadOnlyList<EntityOptionDto>> SearchAsync(string type, string term, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(term);
        return SearchCoreAsync(type, term, cancellationToken);
    }

    private static List<EntityOptionDto> Options<T>(IReadOnlyList<T> rows, Func<T, Guid> id, Func<T, string> label) =>
        [.. rows.Select(r => new EntityOptionDto(id(r), label(r)))];

    private static string Label(Contact contact) =>
        string.IsNullOrWhiteSpace(contact.CompanyName) ? $"{contact.FirstName} {contact.LastName}".Trim() : contact.CompanyName.Trim();

    private static string Label(Employee employee) =>
        string.IsNullOrWhiteSpace(employee.FullName) ? $"{employee.FirstName} {employee.LastName}".Trim() : employee.FullName;

    private static string Label(PrjProject project) => $"{project.ProjectNumber} {project.Name}".Trim();

    private async Task<IReadOnlyDictionary<Guid, string>> LabelsCoreAsync(string type, IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken)
    {
        if (ids.Count == 0)
        {
            return new Dictionary<Guid, string>();
        }

        switch (type)
        {
            case CertifiedMailVocabulary.Customer:
            case CertifiedMailVocabulary.Supplier:
                var found = await contacts.ListAsync(c => ids.Contains(c.Id), cancellationToken).ConfigureAwait(false);
                return found.ToDictionary(c => c.Id, Label);
            case CertifiedMailVocabulary.Employee:
                var people = await employees.ListAsync(e => ids.Contains(e.Id), cancellationToken).ConfigureAwait(false);
                return people.ToDictionary(e => e.Id, Label);
            case CertifiedMailVocabulary.Project:
                var work = await projects.ListAsync(p => ids.Contains(p.Id), cancellationToken).ConfigureAwait(false);
                return work.ToDictionary(p => p.Id, Label);
            default:
                return new Dictionary<Guid, string>();
        }
    }

    private async Task<IReadOnlyList<EntityOptionDto>> SearchCoreAsync(string type, string term, CancellationToken cancellationToken)
    {
        var needle = term.Trim().ToUpperInvariant();
        var all = needle.Length == 0;
#pragma warning disable CA1304, CA1311, CA1862, MA0011 // Translated to SQL: culture and comparison overloads are not translatable.
        switch (type)
        {
            case CertifiedMailVocabulary.Customer:
            case CertifiedMailVocabulary.Supplier:
                var supplier = string.Equals(type, CertifiedMailVocabulary.Supplier, StringComparison.Ordinal);
                var people = contacts.Query()
                    .Where(c => c.Type.Contains(CertifiedMailVocabulary.Supplier) == supplier)
                    .Where(c => all || (c.CompanyName ?? string.Empty).ToUpper().Contains(needle)
                        || (c.LastName ?? string.Empty).ToUpper().Contains(needle)
                        || (c.VatNumber ?? string.Empty).ToUpper().Contains(needle))
                    .OrderBy(c => c.CompanyName).ThenBy(c => c.LastName).Take(SearchLimit);
                return Options(await executor.ToListAsync(people, cancellationToken).ConfigureAwait(false), c => c.Id, Label);
            case CertifiedMailVocabulary.Employee:
                var staff = employees.Query()
                    .Where(e => all || e.FullName.ToUpper().Contains(needle) || e.LastName.ToUpper().Contains(needle))
                    .OrderBy(e => e.LastName).ThenBy(e => e.FirstName).Take(SearchLimit);
                return Options(await executor.ToListAsync(staff, cancellationToken).ConfigureAwait(false), e => e.Id, Label);
            case CertifiedMailVocabulary.Project:
                var work = projects.Query()
                    .Where(p => all || p.ProjectNumber.ToUpper().Contains(needle) || p.Name.ToUpper().Contains(needle))
                    .OrderBy(p => p.ProjectNumber).Take(SearchLimit);
                return Options(await executor.ToListAsync(work, cancellationToken).ConfigureAwait(false), p => p.Id, Label);
            default:
                return [];
        }
#pragma warning restore CA1304, CA1311, CA1862, MA0011
    }
}
