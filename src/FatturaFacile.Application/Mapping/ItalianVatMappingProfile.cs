// <copyright file="ItalianVatMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.ItalianVat.Goods;
using FatturaFacile.Application.ItalianVat.Prints;
using FatturaFacile.Application.ItalianVat.Registers;
using FatturaFacile.Application.ItalianVat.Sections;
using FatturaFacile.Application.Ledger;
using FatturaFacile.Domain.ItalianVat;

namespace FatturaFacile.Application.Mapping;

/// <summary>
/// The mappings of the Italian VAT entities.
/// </summary>
public sealed class ItalianVatMappingProfile : Profile
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ItalianVatMappingProfile"/> class.
    /// </summary>
    public ItalianVatMappingProfile()
    {
        _ = CreateMap<ItalianVatSection, ItalianVatSectionDto>();
        _ = CreateMap<ItalianVatGoodsMovement, ItalianVatGoodsMovementDto>();
        _ = CreateMap<ItalianVatRegisterEntry, ItalianVatRegisterEntryDto>();
        _ = CreateMap<ItalianVatRegisterPrint, ItalianVatRegisterPrintDto>()
            .ForCtorParam(nameof(ItalianVatRegisterPrintDto.PrintedAt), options => options.MapFrom(print => LedgerDateFormat.Instant(print.PrintedAt)))
            .ForMember(dto => dto.PrintedAt, options => options.MapFrom(print => LedgerDateFormat.Instant(print.PrintedAt)));
    }
}
