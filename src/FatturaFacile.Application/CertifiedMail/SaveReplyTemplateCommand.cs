// <copyright file="SaveReplyTemplateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>Adds or changes a reply template of the company.</summary>
/// <param name="Id">The template to change; null to add.</param>
/// <param name="Code">The code.</param>
/// <param name="Jurisdiction">IT or CH.</param>
/// <param name="Locale">it, de, fr or en.</param>
/// <param name="Name">The name.</param>
/// <param name="SubjectTemplate">The subject.</param>
/// <param name="BodyTemplate">The body.</param>
/// <param name="ApplicableCategories">The act categories.</param>
/// <param name="IsActive">Whether it is offered.</param>
public sealed record SaveReplyTemplateCommand(
    Guid? Id,
    Optional<string?> Code,
    Optional<string?> Jurisdiction,
    Optional<string?> Locale,
    Optional<string?> Name,
    Optional<string?> SubjectTemplate,
    Optional<string?> BodyTemplate,
    Optional<IReadOnlyList<string>?> ApplicableCategories,
    Optional<bool?> IsActive) : ICommand<ReplyTemplateDto>;
