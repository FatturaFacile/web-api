// <copyright file="ContractTemplatePreviewDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ContractAuthoring.Common;

/// <summary>
/// The text a template assembles into, nothing is stored.
/// </summary>
/// <param name="Body">The assembled text.</param>
public sealed record ContractTemplatePreviewDto(string Body);
