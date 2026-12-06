// <copyright file="ContactPricingLookupTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Catalog.PriceLists;
using FatturaFacile.Domain.Crm;
using FatturaFacile.UnitTests.TestDoubles;
using static FatturaFacile.UnitTests.TestDoubles.CrmFixtures;

namespace FatturaFacile.UnitTests.Application.Catalog.PriceLists;

public sealed class ContactPricingLookupTests
{
    [Fact]
    public async Task Lookup_ReadsTheContactRepository()
    {
        var priceListId = Guid.NewGuid();
        var contact = Contact("Acme");
        contact.SetCommercialTerms(priceListId, null);
        var plain = Contact("Plain");
        var lookup = new ContactPricingLookup(new InMemoryRepository<Contact>(contact, plain));

        Assert.True(await lookup.ExistsAsync(contact.Id, CancellationToken.None));
        Assert.False(await lookup.ExistsAsync(Guid.NewGuid(), CancellationToken.None));
        Assert.Equal(priceListId, await lookup.GetPriceListIdAsync(contact.Id, CancellationToken.None));
        Assert.Null(await lookup.GetPriceListIdAsync(plain.Id, CancellationToken.None));
        Assert.Null(await lookup.GetPriceListIdAsync(Guid.NewGuid(), CancellationToken.None));
    }
}
