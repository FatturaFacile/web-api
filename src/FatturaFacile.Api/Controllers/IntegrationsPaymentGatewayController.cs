// <copyright file="IntegrationsPaymentGatewayController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Integrations;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.TransferPricing;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Integrations.Payments;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The online payment provider of the tenant.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="tenants">The tenant provider.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(IntegrationsRoutes.Root + "/payment-gateway")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class IntegrationsPaymentGatewayController(ISender mediator, ITenantProvider tenants, ResourceMessages messages) : ControllerBase
{
    /// <summary>The settings, without the credentials.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The settings.</returns>
    [HttpGet(Name = "integrations.payment-gateway.show")]
    [ModuleAccess(IntegrationsRoutes.Module)]
    [ProducesResponseType<ApiResponse<PaymentGatewayDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Show(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetPaymentGatewayQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("integrations.messages.payment_gateway_loaded", "Payment gateway loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(WithWebhookUrl(result), message));
    }

    /// <summary>Chooses the provider and stores its credentials protected.</summary>
    /// <param name="command">The settings.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored settings.</returns>
    [HttpPut(Name = "integrations.payment-gateway.update")]
    [ModuleAccess(IntegrationsRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PaymentGatewayDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Update([FromBody] UpdatePaymentGatewayCommand command, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("integrations.messages.payment_gateway_saved", "Payment gateway saved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(WithWebhookUrl(result), message));
    }

    private PaymentGatewayDto WithWebhookUrl(PaymentGatewayDto settings) =>
        settings with { WebhookUrl = $"{Request.Scheme}://{Request.Host}{Request.PathBase}/api/v1/webhooks/payment-links/{tenants.TenantId:D}" };
}
