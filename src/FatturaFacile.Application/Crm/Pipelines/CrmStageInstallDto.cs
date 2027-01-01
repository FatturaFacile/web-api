// <copyright file="CrmStageInstallDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Pipelines;

/// <summary>The stages after the default ones were installed.</summary>
public sealed class CrmStageInstallDto
{
    /// <summary>Gets or sets the created.</summary>
    public int Created { get; set; }

    /// <summary>Gets or sets the data.</summary>
    public IReadOnlyList<CrmStageDto> Data { get; set; } = [];
}
