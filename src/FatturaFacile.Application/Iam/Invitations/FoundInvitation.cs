// <copyright file="FoundInvitation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Platform;

namespace FatturaFacile.Application.Iam.Invitations;

/// <summary>
/// A pending invitation with the data needed to preview or accept it.
/// </summary>
/// <param name="Invitation">The invitation.</param>
/// <param name="Tenant">The inviting tenant.</param>
/// <param name="Account">The existing account of the invited address, or <see langword="null"/>.</param>
public sealed record FoundInvitation(TenantInvitation Invitation, Tenant Tenant, AccountInfo? Account);
