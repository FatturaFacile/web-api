// <copyright file="PrintItalianTranslationQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Portal;
using MediatR;

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>Prints the Italian translation of an issued foreign-language invoice (Art. 21 DPR 633/72).</summary>
/// <param name="Id">The invoice.</param>
public sealed record PrintItalianTranslationQuery(Guid Id) : IRequest<PortalPdfFileDto>;
