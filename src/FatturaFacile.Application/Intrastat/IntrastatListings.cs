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
}
