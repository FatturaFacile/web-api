// <copyright file="ChangeRequestListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.HumanResources;

namespace FatturaFacile.Application.HumanResources.ChangeRequests;

/// <summary>The grid columns of the change requests.</summary>
public static class ChangeRequestListing
{
    /// <summary>Gets the columns.</summary>
    public static GridColumnMap<ProfileChangeRequest> Columns { get; } = new GridColumnMap<ProfileChangeRequest>()
        .Add("id", x => x.Id)
        .Add("employee_id", x => x.EmployeeId)
        .Add("field_group", x => x.FieldGroup)
        .Add("status", x => x.Status)
        .Add("created_at", x => x.CreatedAt);
}
