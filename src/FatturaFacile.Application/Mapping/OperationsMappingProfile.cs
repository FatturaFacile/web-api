// <copyright file="OperationsMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Operations.Alerts;
using FatturaFacile.Domain.Operations;

namespace FatturaFacile.Application.Mapping;

/// <summary>
/// AutoMapper profile of the operations features (alerts).
/// </summary>
public sealed class OperationsMappingProfile : Profile
{
    /// <summary>
    /// Initializes a new instance of the <see cref="OperationsMappingProfile"/> class.
    /// </summary>
    public OperationsMappingProfile()
    {
        _ = CreateMap<Alert, AlertDto>();
    }
}
