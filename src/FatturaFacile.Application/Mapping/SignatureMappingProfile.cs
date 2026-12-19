// <copyright file="SignatureMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using AutoMapper;
using FatturaFacile.Application.ElectronicSignature;
using FatturaFacile.Domain.ElectronicSignature;

namespace FatturaFacile.Application.Mapping;

/// <summary>Maps the electronic signature entities.</summary>
public sealed class SignatureMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="SignatureMappingProfile"/> class.</summary>
    public SignatureMappingProfile()
    {
        _ = CreateMap<SignatureRecipient, SignatureRecipientDto>()
            .ForMember(d => d.SignatureBox, o => o.MapFrom(s => SignatureJson.ReadBox(s.SignatureBoxJson)));
        _ = CreateMap<SignatureEnvelope, SignatureEnvelopeDto>()
            .ForMember(d => d.HasSignedDocument, o => o.MapFrom(s => s.SignedPath != null))
            .ForMember(d => d.Sandbox, o => o.MapFrom(s => SignatureJson.ReadMetadata(s.MetadataJson).Sandbox))
            .ForMember(d => d.Recipients, o => o.Ignore());
        _ = CreateMap<SignatureProviderConfig, SignatureProviderConfigDto>()
            .ForMember(d => d.HasCertificate, o => o.MapFrom(s => !string.IsNullOrEmpty(s.CertificatePath)))
            .ForMember(d => d.Settings, o => o.MapFrom(s => SignatureJson.ReadSettings(s.SettingsJson)))
            .ForMember(d => d.ConfiguredCredentials, o => o.Ignore());
        _ = CreateMap<SignatureTemplate, SignatureTemplateDto>()
            .ForMember(d => d.ReminderDays, o => o.MapFrom(s => SignatureJson.ReadNumbers(s.ReminderDaysJson)));
        _ = CreateMap<SignatureAuditLog, SignatureAuditEntryDto>()
            .ForMember(d => d.Metadata, o => o.MapFrom(s => Parse(s.MetadataJson)))
            .ForMember(d => d.HasTimestampToken, o => o.MapFrom(s => s.TimestampToken != null));
    }

    private static JsonElement? Parse(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return null;
        }

        using var document = JsonDocument.Parse(json);
        return document.RootElement.Clone();
    }
}
