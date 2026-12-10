// <copyright file="SupportBootstrapResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupportBootstrap;

/// <summary>
/// The outcome of the support account bootstrap (Laravel "SupportUserBootstrapResult").
/// </summary>
/// <param name="Created">Whether the account was created by this call.</param>
/// <param name="Email">The e-mail address of the account.</param>
/// <param name="EmailDispatched">Whether the credentials were handed to the mail transport.</param>
/// <param name="User">The account.</param>
/// <param name="Message">The English message of the outcome.</param>
public sealed record SupportBootstrapResult(bool Created, string Email, bool EmailDispatched, SupportUserDto User, string Message);
