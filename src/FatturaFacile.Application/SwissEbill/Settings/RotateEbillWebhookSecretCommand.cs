// <copyright file="RotateEbillWebhookSecretCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.SwissEbill.Settings;

/// <summary>
/// Issues a new webhook secret, returned once.
/// </summary>
/// <param name="IssuerId">The issuer, or <see langword="null"/> for the default one (created on first use).</param>
public sealed record RotateEbillWebhookSecretCommand(Guid? IssuerId = null) : ICommand<EbillSettingDto>, ITransactionalRequest;
