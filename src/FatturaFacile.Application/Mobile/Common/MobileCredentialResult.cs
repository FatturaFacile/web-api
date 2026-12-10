// <copyright file="MobileCredentialResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Mobile.Common;

/// <summary>
/// The verdict on the credentials of a mobile sign-in.
/// </summary>
/// <param name="Status">The verdict.</param>
/// <param name="UserId">The account, when the credentials are right.</param>
/// <param name="TenantId">The company the account works in, when it has one.</param>
public sealed record MobileCredentialResult(MobileCredentialStatus Status, Guid? UserId = null, Guid? TenantId = null);
