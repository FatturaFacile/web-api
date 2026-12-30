// <copyright file="InvariantCaseTranslationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Crm;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Persistence;

/// <summary>
/// The invariant casing and the ordinal searches are translated to SQL; other comparisons are not.
/// </summary>
public sealed class InvariantCaseTranslationTests
{
    [Fact]
    public async Task CasingAndSearches_RunInTheDatabase()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();

        await db.InGlobalScopeAsync(async context =>
        {
            var contact = new Contact(ContactTypes.Customer, "CH");
            contact.SetLegalProfile(LegalTypes.Company, "Acme 50%_off", null, null);
            context.Contacts.Add(contact);
            _ = await context.SaveChangesAsync();
            var names = context.Contacts.IgnoreQueryFilters().Where(c => c.Id == contact.Id);

            Assert.True(await names.Select(c => c.CompanyName!.ToUpperInvariant()).AnyAsync(n => n == "ACME 50%_OFF"));
            Assert.True(await names.Select(c => c.CompanyName!.ToUpper(CultureInfo.InvariantCulture)).AnyAsync(n => n == "ACME 50%_OFF"));
            Assert.True(await names.Select(c => c.CompanyName!.ToLowerInvariant()).AnyAsync(n => n == "acme 50%_off"));
            Assert.True(await names.Select(c => c.CompanyName!.ToLower(CultureInfo.InvariantCulture)).AnyAsync(n => n == "acme 50%_off"));
            Assert.True(await names.AnyAsync(c => c.CompanyName!.Contains("50%_", StringComparison.OrdinalIgnoreCase)));
            Assert.True(await names.AnyAsync(c => c.CompanyName!.StartsWith("Acme", StringComparison.Ordinal)));
            Assert.False(await names.AnyAsync(c => c.CompanyName!.Contains("5_%", StringComparison.Ordinal)));
            Assert.False(await names.AnyAsync(c => c.CompanyName!.StartsWith("cme", StringComparison.OrdinalIgnoreCase)));
            Assert.True(await names.AnyAsync(c => EF.Functions.Like(c.CompanyName, "A%")));
            Assert.True(await names.AnyAsync(c => c.CompanyName!.Trim() == "Acme 50%_off"));

            // A comparison known only at run time, or one of a culture, has no translation.
            _ = await Assert.ThrowsAsync<InvalidOperationException>(() => ContainsAsync(names, StringComparison.Ordinal));
            _ = await Assert.ThrowsAsync<InvalidOperationException>(() => names.AnyAsync(c => c.CompanyName!.Contains("a", StringComparison.CurrentCulture)));
        });
    }

    private static Task<bool> ContainsAsync(IQueryable<Contact> names, StringComparison comparison) =>
        names.AnyAsync(c => c.CompanyName!.Contains("a", comparison));
}
