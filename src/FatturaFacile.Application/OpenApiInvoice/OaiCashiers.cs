// <copyright file="OaiCashiers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using FatturaFacile.Domain.OpenApiInvoice;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>The cashiers of the active company.</summary>
/// <param name="cashiers">The cashiers.</param>
/// <param name="store">The rows of the company.</param>
public sealed class OaiCashiers(IRepository<OaiCashier> cashiers, OaiStore store)
{
    /// <summary>Applies a cashier answer to a row. A member left out keeps the stored value.</summary>
    /// <param name="row">The row.</param>
    /// <param name="answer">The cashier as the service describes it.</param>
    public static void Apply(OaiCashier row, JsonObject answer)
    {
        ArgumentNullException.ThrowIfNull(row);
        ArgumentNullException.ThrowIfNull(answer);
        row.FiscalId = OaiText.Cut(OaiText.Read(answer, "fiscal_id"), 40) ?? row.FiscalId;
        row.Name = OaiText.Cut(OaiText.Read(answer, "name"), 255) ?? row.Name;
        row.Email = OaiText.Cut(OaiText.Read(answer, "email"), 255) ?? row.Email;
        row.Status = OaiText.Cut(OaiText.Read(answer, "status"), 40) ?? row.Status;
    }

    /// <summary>Gets a cashier of the company.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked cashier.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.EntityNotFoundException">The company has no such cashier.</exception>
    public async Task<OaiCashier> RequireAsync(Guid id, CancellationToken cancellationToken)
    {
        var company = store.CompanyId;
        var row = await cashiers.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        return row is { IsDeleted: false } && row.CompanyId == company ? row : throw OaiErrors.CashierNotFound();
    }

    /// <summary>Gets the tracked cashiers of the company.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The cashiers.</returns>
    public async Task<IReadOnlyList<OaiCashier>> AllAsync(CancellationToken cancellationToken)
    {
        var company = store.CompanyId;
        var found = await cashiers.ListAsync(c => c.CompanyId == company, cancellationToken).ConfigureAwait(false);
        List<OaiCashier> tracked = [];
        foreach (var id in found.Select(c => c.Id))
        {
            if (await cashiers.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) is { } row)
            {
                tracked.Add(row);
            }
        }

        return tracked;
    }
}
