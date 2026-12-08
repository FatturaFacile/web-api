// <copyright file="ItalianVatSectionProvider.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.ItalianVat;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ItalianVat.Sections;

/// <summary>
/// Finds the sectionals and creates the standard ones on first use (Laravel "VatSectionService").
/// </summary>
/// <param name="sections">The sectional repository.</param>
/// <param name="store">The register store.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ItalianVatSectionProvider(IRepository<ItalianVatSection> sections, IItalianVatRegisterStore store, IUnitOfWork unitOfWork)
{
    /// <summary>
    /// Creates the standard sectionals when the tenant never had one.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public async Task EnsureDefaultsAsync(CancellationToken cancellationToken)
    {
        if (await store.HasAnySectionAsync(cancellationToken).ConfigureAwait(false))
        {
            return;
        }

        foreach (var section in ItalianVatSectionDefaults.Create())
        {
            await sections.AddAsync(section, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Finds a sectional of the tenant.
    /// </summary>
    /// <param name="id">The sectional identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The sectional.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">It does not exist.</exception>
    public async Task<ItalianVatSection> FindAsync(Guid id, CancellationToken cancellationToken) =>
        await sections.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw ItalianVatRefusals.SectionMissing();

    /// <summary>
    /// Lists the sectionals ordered by register and code.
    /// </summary>
    /// <param name="registerType">An optional register.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The sectionals.</returns>
    public async Task<IReadOnlyList<ItalianVatSection>> ListAsync(string? registerType, CancellationToken cancellationToken)
    {
        await EnsureDefaultsAsync(cancellationToken).ConfigureAwait(false);
        var found = await sections.ListAsync(registerType is null ? null : s => s.RegisterType == registerType, cancellationToken).ConfigureAwait(false);
        return [.. found.OrderBy(s => s.RegisterType, StringComparer.Ordinal).ThenBy(s => s.Code, StringComparer.Ordinal)];
    }

    /// <summary>
    /// Gets the chosen sectional of a receipts or goods register, or the first one by code when none is chosen.
    /// </summary>
    /// <param name="id">The chosen sectional.</param>
    /// <param name="registerType">Receipts or third-party goods.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The sectional.</returns>
    /// <exception cref="BusinessRuleViolationException">The chosen sectional belongs to another register.</exception>
    /// <exception cref="EntityNotFoundException">The sectional does not exist.</exception>
    public async Task<ItalianVatSection> ResolveAsync(Guid? id, string registerType, CancellationToken cancellationToken)
    {
        if (id is { } chosen)
        {
            var section = await FindAsync(chosen, cancellationToken).ConfigureAwait(false);
            return string.Equals(section.RegisterType, registerType, StringComparison.Ordinal)
                ? section
                : throw ItalianVatRefusals.WrongRegister(registerType);
        }

        var found = await ListAsync(registerType, cancellationToken).ConfigureAwait(false);
        return found.Count > 0 ? found[0] : throw ItalianVatRefusals.SectionMissing();
    }
}
