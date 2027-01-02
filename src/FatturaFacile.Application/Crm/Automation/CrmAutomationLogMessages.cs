// <copyright file="CrmAutomationLogMessages.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Automation;

/// <summary>The codes of the messages the automation writes to the step log; they are translated when read.</summary>
public static class CrmAutomationLogMessages
{
    /// <summary>No marketing e-mail consent.</summary>
    public const string NoConsent = "no_consent";

    /// <summary>The subject has no e-mail address.</summary>
    public const string NoEmail = "no_email";

    /// <summary>A task step without a subject.</summary>
    public const string OwnerTask = "owner_task";

    /// <summary>The message could not be sent.</summary>
    public const string SendFailed = "send_failed";
}
