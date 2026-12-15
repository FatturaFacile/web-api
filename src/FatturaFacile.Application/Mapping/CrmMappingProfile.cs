// <copyright file="CrmMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Crm.Contacts;
using FatturaFacile.Application.Crm.Portal;
using FatturaFacile.Domain.Crm;

namespace FatturaFacile.Application.Mapping;

/// <summary>
/// AutoMapper maps of the CRM entities to their API representations.
/// </summary>
public sealed class CrmMappingProfile : Profile
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CrmMappingProfile"/> class.
    /// </summary>
    public CrmMappingProfile()
    {
        AllowNullCollections = true;
        _ = CreateMap<ContactAddress, ContactAddressDto>();
        _ = CreateMap<ContactPerson, ContactPersonDto>();
        _ = CreateMap<Contact, ContactDto>()
            .ForCtorParam(nameof(ContactDto.Addresses), options => options.MapFrom(_ => (IReadOnlyList<ContactAddressDto>?)null))
            .ForCtorParam(nameof(ContactDto.Persons), options => options.MapFrom(_ => (IReadOnlyList<ContactPersonDto>?)null));
        _ = CreateMap<PortalSetting, PortalSettingDto>();
    }
}
