// <copyright file="MakeDefaultEbillIssuerCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.SwissEbill.Settings;

/// <summary>
/// Makes an issuer the default one.
/// </summary>
/// <param name="Id">The issuer.</param>
public sealed record MakeDefaultEbillIssuerCommand(Guid Id) : ICommand<EbillSettingDto>, ITransactionalRequest;
