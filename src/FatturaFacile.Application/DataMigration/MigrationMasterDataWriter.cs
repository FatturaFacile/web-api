// <copyright file="MigrationMasterDataWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using FatturaFacile.Application.BulkOperations;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.DataMigration;

/// <summary>Writes accounts, contacts, products and employees, reusing the record adapters of the bulk operations.</summary>
/// <param name="adapters">The adapters.</param>
/// <param name="addresses">The addresses.</param>
/// <param name="employees">The employees.</param>
/// <param name="accounts">The ledger accounts.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class MigrationMasterDataWriter(
    BulkRecordAdapters adapters,
    IRepository<ContactAddress> addresses,
    IRepository<Employee> employees,
    IRepository<LedgerAccount> accounts,
    IUnitOfWork unitOfWork)
{
    /// <summary>Writes the rows of one entity.</summary>
    /// <param name="context">The commit.</param>
    /// <param name="entity">The entity.</param>
    /// <param name="rows">The rows.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task WriteAsync(MigrationWriteContext context, string entity, IReadOnlyList<MigrationRow> rows, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(entity);
        ArgumentNullException.ThrowIfNull(rows);
        return entity switch
        {
            MigrationEntities.ChartOfAccounts => AccountsAsync(context, rows, cancellationToken),
            MigrationEntities.Customers => ContactsAsync(context, "customers", rows, cancellationToken),
            MigrationEntities.Vendors => ContactsAsync(context, "suppliers", rows, cancellationToken),
            MigrationEntities.Products => ProductsAsync(context, rows, cancellationToken),
            MigrationEntities.Employees => EmployeesAsync(context, rows, cancellationToken),
            _ => Task.CompletedTask,
        };
    }

    private static Dictionary<string, string?> Values(MigrationRow row, params string[] columns) =>
        columns.ToDictionary(c => c, row.Text, StringComparer.Ordinal);

    private async Task SaveAsync(CancellationToken cancellationToken) =>
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

    private async Task AccountsAsync(MigrationWriteContext context, IReadOnlyList<MigrationRow> rows, CancellationToken cancellationToken)
    {
        var ids = (await accounts.ListAsync(a => a.TenantId == context.Job.TenantId, cancellationToken).ConfigureAwait(false))
            .GroupBy(a => a.AccountCode, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.First().Id, StringComparer.OrdinalIgnoreCase);
        var adapter = adapters.For("chart_of_accounts");
        var pending = rows.ToList();
        while (pending.Count > 0)
        {
            // Parents come before their children; rows waiting for each other are a loop.
            var ready = pending.Where(r => r.Text("parent_code") is not { } parent || ids.ContainsKey(parent)).ToList();
            if (ready.Count == 0)
            {
                throw MigrationWriteErrors.Row(pending[0].Index, "The parent accounts form a loop.");
            }

            foreach (var row in ready)
            {
                var values = Values(row, "code", "name", "type", "currency", "standard");
                values["parent_account_id"] = row.Text("parent_code") is { } parent ? ids[parent].ToString("D") : null;
                var id = await MigrationWriteErrors.GuardAsync(row.Index, () => adapter.CreateAsync("chart_of_accounts", values, cancellationToken)).ConfigureAwait(false);
                await SaveAsync(cancellationToken).ConfigureAwait(false);
                ids[row.Text("code")!] = id;
                context.Created(MigrationRecordKinds.Account, id);
                context.Imported[row.Id] = id;
                _ = pending.Remove(row);
            }
        }
    }

    private async Task ContactsAsync(MigrationWriteContext context, string bulkEntity, IReadOnlyList<MigrationRow> rows, CancellationToken cancellationToken)
    {
        var adapter = adapters.For(bulkEntity);
        foreach (var row in rows)
        {
            var values = Values(row, "company_name", "country", "vat_number", "uid_number", "fiscal_code", "email", "phone", "iban", "qr_iban", "sdi_code", "pec", "payment_terms_days");
            var id = await MigrationWriteErrors.GuardAsync(row.Index, async () =>
            {
                var created = await adapter.CreateAsync(bulkEntity, values, cancellationToken).ConfigureAwait(false);
                context.Created(MigrationRecordKinds.Contact, created);
                if (row.Text("street") is { } street && row.Text("postal_code") is { } postalCode && row.Text("city") is { } city)
                {
                    var address = new ContactAddress(created, street, postalCode, city, row.Text("country")!);
                    address.SetDefault(isDefault: true);
                    await addresses.AddAsync(address, cancellationToken).ConfigureAwait(false);
                    context.Created(MigrationRecordKinds.Address, address.Id);
                }

                return created;
            }).ConfigureAwait(false);
            await SaveAsync(cancellationToken).ConfigureAwait(false);
            context.Imported[row.Id] = id;
        }
    }

    private async Task ProductsAsync(MigrationWriteContext context, IReadOnlyList<MigrationRow> rows, CancellationToken cancellationToken)
    {
        var adapter = adapters.For("products");
        foreach (var row in rows)
        {
            var values = Values(row, "sku", "name", "description", "unit_measure", "sale_price", "cost_price", "tax_rate", "barcode");
            var id = await MigrationWriteErrors.GuardAsync(row.Index, () => adapter.CreateAsync("products", values, cancellationToken)).ConfigureAwait(false);
            await SaveAsync(cancellationToken).ConfigureAwait(false);
            context.Created(MigrationRecordKinds.Product, id);
            context.Imported[row.Id] = id;
        }
    }

    private async Task EmployeesAsync(MigrationWriteContext context, IReadOnlyList<MigrationRow> rows, CancellationToken cancellationToken)
    {
        foreach (var row in rows)
        {
            // No user account is created: access is granted by invitation, never by an imported file.
            var employee = new Employee
            {
                EmployeeNumber = "MIG-" + RandomNumberGenerator.GetString("ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789", 10),
                FirstName = row.Text("first_name")!,
                LastName = row.Text("last_name")!,
                FullName = $"{row.Text("first_name")} {row.Text("last_name")}",
                WorkEmail = row.Text("email")!,
                HireDate = row.Date("hire_date")!.Value,
                BaseAnnualSalary = row.Amount("base_salary"),
                Currency = row.Text("currency") ?? "EUR",
                SwissAhvNumber = row.Text("social_security_number"),
                ItalianCodiceFiscale = row.Text("fiscal_code"),
                Iban = row.Text("iban"),
                EmploymentStatus = EmploymentStatuses.Onboarding,
                LegalEntityId = context.Job.CompanyId,
            };
            await employees.AddAsync(employee, cancellationToken).ConfigureAwait(false);
            await SaveAsync(cancellationToken).ConfigureAwait(false);
            context.Created(MigrationRecordKinds.Employee, employee.Id);
            context.Imported[row.Id] = employee.Id;
        }
    }
}
