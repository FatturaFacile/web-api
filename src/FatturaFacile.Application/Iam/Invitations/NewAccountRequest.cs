// <copyright file="NewAccountRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Invitations;

/// <summary>
/// The data of an account created by an invitation or by a tenant registration.
/// </summary>
/// <param name="Email">The e-mail address (also the user name).</param>
/// <param name="Name">The display name.</param>
/// <param name="FirstName">The first name, when known.</param>
/// <param name="LastName">The last name, when known.</param>
/// <param name="Password">The password.</param>
/// <param name="TenantId">The tenant that becomes the active tenant of the account; <see cref="Guid.Empty"/> for an account without a tenant.</param>
/// <param name="EmailConfirmed">Whether the e-mail address is already proven (an invitation proves it, a registration does not).</param>
public sealed record NewAccountRequest(string Email, string Name, string? FirstName, string? LastName, string Password, Guid TenantId, bool EmailConfirmed);
