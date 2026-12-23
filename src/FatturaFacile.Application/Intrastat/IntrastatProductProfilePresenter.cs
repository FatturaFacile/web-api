// <copyright file="IntrastatProductProfilePresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Intrastat;

namespace FatturaFacile.Application.Intrastat;

/// <summary>Builds the product profiles the API returns.</summary>
/// <param name="mapper">The mapper.</param>
public sealed class IntrastatProductProfilePresenter(IMapper mapper)
{
    /// <summary>Presents a profile with the name of its product.</summary>
    /// <param name="row">The profile and the name.</param>
    /// <returns>What is returned.</returns>
    public IntrastatProductProfileDto Present(IntrastatProductProfileRow row)
    {
        ArgumentNullException.ThrowIfNull(row);
        return Present(row.Profile, row.ProductName);
    }

    /// <summary>Presents a profile with the name of its product.</summary>
    /// <param name="profile">The profile.</param>
    /// <param name="productName">The name of the product.</param>
    /// <returns>What is returned.</returns>
    public IntrastatProductProfileDto Present(IntrastatProductProfile profile, string? productName)
    {
        ArgumentNullException.ThrowIfNull(profile);
        return mapper.Map<IntrastatProductProfileDto>(profile) with { ProductName = productName };
    }
}
