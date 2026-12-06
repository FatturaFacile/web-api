// <copyright file="PreviewInvitationQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Iam.Invitations;

/// <summary>
/// Shows a pending tenant invitation to its invitee (anonymous). Unknown, revoked, accepted and expired invitations are
/// a 404.
/// </summary>
/// <param name="Token">The opaque token of the invitation link.</param>
public sealed record PreviewInvitationQuery(string? Token) : IQuery<InvitationPreviewDto>;
