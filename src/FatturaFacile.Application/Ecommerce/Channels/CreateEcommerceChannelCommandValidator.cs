// <copyright file="CreateEcommerceChannelCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ecommerce.Common;

namespace FatturaFacile.Application.Ecommerce.Channels;

/// <summary>
/// Validates <see cref="CreateEcommerceChannelCommand"/>.
/// </summary>
/// <param name="hosts">The check of the hosts the server may call.</param>
public sealed class CreateEcommerceChannelCommandValidator(IOutboundHostChecker hosts)
    : EcommerceChannelFieldsValidator<CreateEcommerceChannelCommand>(isCreate: true, hosts);
