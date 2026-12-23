// <copyright file="IntrastatListings.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Intrastat;

namespace FatturaFacile.Application.Intrastat;

/// <summary>The grid columns of the lists of INTRASTAT.</summary>
public static class IntrastatListings
{
    /// <summary>Gets the columns of the declarations.</summary>
    public static GridColumnMap<IntrastatDeclaration> Declarations { get; } = new GridColumnMap<IntrastatDeclaration>()
        .Add("id", x => x.Id)
        .Add("flow", x => x.Flow)
        .Add("year", x => x.Year)
        .Add("periodicity", x => x.Periodicity)
        .Add("period", x => x.Period)
        .Add("reference_number", x => x.ReferenceNumber)
        .Add("content_code", x => x.ContentCode)
        .Add("special_case_code", x => x.SpecialCaseCode)
        .Add("status", x => x.Status)
        .Add("protocol_number", x => x.ProtocolNumber)
        .Add("submitted_at", x => x.SubmittedAt)
        .Add("created_at", x => x.CreatedAt);

    /// <summary>Gets the columns of the product profiles.</summary>
    public static GridColumnMap<IntrastatProductProfile> ProductProfiles { get; } = new GridColumnMap<IntrastatProductProfile>()
        .Add("id", x => x.Id)
        .Add("product_id", x => x.ProductId)
        .Add("supply_kind", x => x.SupplyKind)
        .Add("cn8_code", x => x.Cn8Code)
        .Add("service_code", x => x.ServiceCode)
        .Add("origin_country_code", x => x.OriginCountryCode)
        .Add("origin_province_code", x => x.OriginProvinceCode)
        .Add("updated_at", x => x.UpdatedAt);
}
