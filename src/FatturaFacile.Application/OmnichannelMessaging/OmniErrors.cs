// <copyright file="OmniErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>The refusals of the messaging endpoints.</summary>
public static class OmniErrors
{
    /// <summary>The account does not exist for the tenant.</summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException AccountNotFound() => new("omnichannel_account_not_found", "Messaging account not found.", parameters: null);

    /// <summary>The template does not exist for the tenant.</summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException TemplateNotFound() => new("omnichannel_template_not_found", "Message template not found.", parameters: null);

    /// <summary>The template names an account the tenant does not have.</summary>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException UnknownAccount() => new("omnichannel_unknown_account", "account_id", "The messaging account does not exist.");

    /// <summary>The account already has this code in this language.</summary>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException DuplicateTemplate() => new("omnichannel_duplicate_template", "template_code", "The account already has a template with this code and language.");
}
