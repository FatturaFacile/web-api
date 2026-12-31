// <copyright file="ICollaborationMentionNotifier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Collaboration;

/// <summary>Tells members that a colleague mentioned them. In-app and e-mail delivery belong to the communication module.</summary>
public interface ICollaborationMentionNotifier
{
    /// <summary>Delivers the notice.</summary>
    /// <param name="notice">The notice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task NotifyAsync(CollaborationMentionNotice notice, CancellationToken cancellationToken);
}
