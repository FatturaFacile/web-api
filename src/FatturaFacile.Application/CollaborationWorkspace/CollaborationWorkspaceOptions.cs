// <copyright file="CollaborationWorkspaceOptions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>The applications of the installation on the platforms (section "CollaborationWorkspace"). Secrets come from the environment.</summary>
public sealed class CollaborationWorkspaceOptions
{
    /// <summary>The configuration section.</summary>
    public const string SectionName = "CollaborationWorkspace";

    /// <summary>Gets or sets the page of the web application the providers send the browser back to.</summary>
    public Uri RedirectUri { get; set; } = new("https://localhost:4200/integrations/collaboration/oauth-callback");

    /// <summary>Gets or sets how long an authorisation can take.</summary>
    public int StateTtlMinutes { get; set; } = 10;

    /// <summary>Gets or sets how long a sent approval card can be actioned.</summary>
    public int CardTtlHours { get; set; } = 72;

    /// <summary>Gets or sets the Slack app.</summary>
    public SlackAppOptions Slack { get; set; } = new();

    /// <summary>Gets or sets the Microsoft Entra application.</summary>
    public MicrosoftAppOptions Teams { get; set; } = new();

    /// <summary>Gets or sets the Google OAuth client.</summary>
    public GoogleAppOptions Google { get; set; } = new();
}
