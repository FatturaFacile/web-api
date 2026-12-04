<?php

declare(strict_types=1);

namespace Modules\OpenApiInvoice\Infrastructure\Gateways;

use Modules\OpenApiInvoice\Application\Ports\OpenApiInvoiceGatewayInterface;
use Modules\OpenApiInvoice\Domain\Exceptions\NotConfiguredException;
use Modules\OpenApiInvoice\Models\OaiSetting;

/**
 * Builds the gateway of the active company from its stored connection (environment, token, timeout). Tests replace the
 * binding of OpenApiInvoiceGatewayInterface, or fake the Http client the transport runs on.
 */
final class OpenApiGatewayFactory
{
    public function __construct(private readonly ApiCallLogger $logger) {}

    public function for(OaiSetting $setting, bool $requireEnabled = true): OpenApiInvoiceGatewayInterface
    {
        if (! $setting->hasToken()) {
            throw new NotConfiguredException('token_missing');
        }

        if ($requireEnabled && ! $setting->is_enabled) {
            throw new NotConfiguredException('integration_disabled');
        }

        return new HttpOpenApiInvoiceGateway(new OpenApiHttpTransport(
            $setting->environment,
            (string) $setting->api_token,
            $setting->timeout_seconds > 0 ? $setting->timeout_seconds : (int) config('openapi_invoice.timeout_seconds', 30),
            $this->logger,
        ));
    }
}
