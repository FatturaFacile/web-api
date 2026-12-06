// <copyright file="IamMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Iam.Passkeys;
using FatturaFacile.Application.Iam.Sessions;
using FatturaFacile.Application.Iam.TwoFactor;
using FatturaFacile.Domain.Iam;

namespace FatturaFacile.Application.Mapping;

/// <summary>
/// AutoMapper configuration of the authentication and security module.
/// </summary>
public sealed class IamMappingProfile : Profile
{
    /// <summary>
    /// Initializes a new instance of the <see cref="IamMappingProfile"/> class.
    /// </summary>
    public IamMappingProfile()
    {
        _ = CreateMap<TrustedDevice, TrustedDeviceDto>();
        _ = CreateMap<WebAuthnCredential, PasskeyDto>();
        _ = CreateMap<UserSession, UserSessionDto>()
            .ForMember(d => d.Current, o => o.Ignore());
    }
}
