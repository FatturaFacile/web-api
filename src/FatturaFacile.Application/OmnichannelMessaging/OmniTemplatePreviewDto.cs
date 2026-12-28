// <copyright file="OmniTemplatePreviewDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>A rendered preview.</summary>
/// <param name="RenderedBody">The text.</param>
/// <param name="Buttons">The buttons.</param>
public sealed record OmniTemplatePreviewDto(string RenderedBody, IReadOnlyList<OmniButton> Buttons);
