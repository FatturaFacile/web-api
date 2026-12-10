// <copyright file="CreateEcommerceChannelCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ecommerce.Channels;

/// <summary>
/// Creates a channel. The webhook secret is generated when not given and shown in the answer only.
/// </summary>
public sealed record CreateEcommerceChannelCommand : EcommerceChannelFields, ICommand<EcommerceChannelDto>, ITransactionalRequest;
