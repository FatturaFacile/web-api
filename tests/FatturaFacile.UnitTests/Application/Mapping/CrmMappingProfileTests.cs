// <copyright file="CrmMappingProfileTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Crm.Contacts;
using FatturaFacile.Application.Crm.Portal;
using FatturaFacile.Application.Mapping;
using FatturaFacile.Domain.Crm;
using Microsoft.Extensions.Logging.Abstractions;

namespace FatturaFacile.UnitTests.Application.Mapping;

public sealed class CrmMappingProfileTests
{
    [Fact]
    public void Configuration_IsValid() =>
        new MapperConfiguration(cfg => cfg.AddProfile<CrmMappingProfile>(), NullLoggerFactory.Instance).AssertConfigurationIsValid();

    [Fact]
    public void Map_Contact_CopiesTheFieldsWithoutChildren()
    {
        var contact = new Contact(ContactTypes.Customer, "CH");
        contact.SetLegalProfile(LegalTypes.Company, "Acme", null, null);
        contact.SetRegistry(null, null, 12.5m, null, null, null);

        var dto = CreateMapper().Map<ContactDto>(contact);

        Assert.Equal(contact.Id, dto.Id);
        Assert.Equal("Acme", dto.CompanyName);
        Assert.Equal(12.5m, dto.ShareCapital);
        Assert.Equal("unknown", dto.EbillStatus);
        Assert.Null(dto.Addresses);
        Assert.Null(dto.Persons);
    }

    [Fact]
    public void Map_ChildrenAndPortal_CopyTheFields()
    {
        var contact = Guid.NewGuid();
        var address = new ContactAddress(contact, "Main", "8000", "Zurich", "CH");
        var person = new ContactPerson(contact, "Doe");
        var setting = new PortalSetting();
        setting.SetAddress("acme", null);

        var mapper = CreateMapper();

        Assert.Equal("Zurich", mapper.Map<ContactAddressDto>(address).City);
        Assert.Equal("Doe", mapper.Map<ContactPersonDto>(person).LastName);
        Assert.Equal("acme", mapper.Map<PortalSettingDto>(setting).PortalSlug);
    }

    private static IMapper CreateMapper() =>
        new MapperConfiguration(cfg => cfg.AddProfile<CrmMappingProfile>(), NullLoggerFactory.Instance).CreateMapper();
}
