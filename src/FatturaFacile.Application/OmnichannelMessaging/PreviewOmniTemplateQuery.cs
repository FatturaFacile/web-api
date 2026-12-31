// <copyright file="PreviewOmniTemplateQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>Renders a body with sample values.</summary>
/// <param name="TemplateId">The stored template whose body is used.</param>
/// <param name="BodyText">The body when no template is named.</param>
/// <param name="InteractiveButtons">The buttons; null uses those of the template.</param>
/// <param name="Variables">The values by placeholder number.</param>
public sealed record PreviewOmniTemplateQuery(Guid? TemplateId, string? BodyText, IReadOnlyList<OmniButton>? InteractiveButtons, IReadOnlyDictionary<string, string?>? Variables)
    : IRequest<OmniTemplatePreviewDto>;
