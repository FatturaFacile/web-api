// <copyright file="DmsDocumentMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.DocumentManagement;
using FatturaFacile.Domain.DocumentManagement;

namespace FatturaFacile.Application.Mapping;

/// <summary>Maps the documents of the document manager to their views.</summary>
public sealed class DmsDocumentMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="DmsDocumentMappingProfile"/> class.</summary>
    public DmsDocumentMappingProfile()
    {
        _ = CreateMap<DmsDocumentVersion, DmsDocumentVersionDto>()
            .ForMember(d => d.IsAttachmentReference, o => o.MapFrom(s => s.AttachmentId != null))
            .ForMember(d => d.InVault, o => o.MapFrom(s => s.BlobId != null))
            .ForMember(d => d.CaptureMetadata, o => o.Ignore())
            .ForMember(d => d.OcrStatus, o => o.Ignore());
        _ = CreateMap<DmsOcrJob, DmsOcrJobDto>();
        _ = CreateMap<DmsTag, DmsTagItemDto>();
        _ = CreateMap<DmsRetentionPolicy, DmsRetentionPolicyDto>();
        _ = CreateMap<DmsPreservationChainLink, DmsPreservationLinkDto>();
        _ = CreateMap<DmsFolder, DmsFolderDto>()
            .ForMember(d => d.AccessRoles, o => o.MapFrom(s => DmsJson.ReadRoles(s.AccessRolesJson)));
        _ = CreateMap<DmsExtraction, DmsExtractionDto>()
            .ForMember(d => d.ProposedFields, o => o.Ignore())
            .ForMember(d => d.ConfirmedFields, o => o.Ignore());
        _ = CreateMap<DmsDocument, DmsDocumentDto>()
            .ForMember(d => d.FolderName, o => o.Ignore())
            .ForMember(d => d.Signature, o => o.Ignore())
            .ForMember(d => d.Snippet, o => o.Ignore())
            .ForMember(d => d.LinkLabels, o => o.Ignore())
            .ForMember(d => d.AccessRoles, o => o.Ignore())
            .ForMember(d => d.Metadata, o => o.Ignore())
            .ForMember(d => d.IsCheckedOut, o => o.Ignore())
            .ForMember(d => d.Tags, o => o.Ignore())
            .ForMember(d => d.Links, o => o.Ignore())
            .ForMember(d => d.LatestVersion, o => o.Ignore())
            .ForMember(d => d.Versions, o => o.Ignore());
    }
}
