// <copyright file="DeleteEbillIssuerCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.SwissEbill.Settings;

/// <summary>
/// Deletes an issuer that is not the default one and has no transmissions.
/// </summary>
/// <param name="Id">The issuer.</param>
public sealed record DeleteEbillIssuerCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;
