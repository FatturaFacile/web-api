// <copyright file="PrintTemplateDtos.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.CustomFields;

namespace FatturaFacile.Application.CustomFields.Printing;

/// <summary>Builds the answers of the print templates.</summary>
public static class PrintTemplateDtos
{
    /// <summary>Maps a template.</summary>
    /// <param name="mapper">The mapper.</param>
    /// <param name="template">The template.</param>
    /// <param name="full">Whether the blocks and the style sheet are included.</param>
    /// <returns>The answer.</returns>
    public static PrintTemplateDto Of(IMapper mapper, CustomPrintTemplate template, bool full)
    {
        ArgumentNullException.ThrowIfNull(mapper);
        var dto = mapper.Map<PrintTemplateDto>(template);
        return full ? dto : dto with { Blocks = null, CustomCss = null };
    }
}
