<?php

declare(strict_types=1);

namespace Modules\PagoPaEbillHub\Infrastructure\Gateways;

use Modules\PagoPaEbillHub\Application\Ports\AppIoNotifierInterface;
use Modules\PagoPaEbillHub\Application\Ports\PagoPaGatewayInterface;
use Modules\PagoPaEbillHub\Domain\Enums\PagoPaProvider;
use Modules\PagoPaEbillHub\Domain\Exceptions\HubException;
use Modules\PagoPaEbillHub\Models\PagoPaIntermediaryConfig;

/**
 * Picks the gateway and the App IO notifier of a creditor institution: the offline simulators, or the HTTP clients of the technical partner. Production
 * never silently falls back to a simulator: a sandbox configuration is refused there.
 */
final class PagoPaGatewayFactory
{
    public function __construct(
        private readonly SandboxPagoPaGateway $sandbox,
        private readonly HttpPagoPaGateway $http,
        private readonly SandboxAppIoNotifier $sandboxAppIo,
        private readonly HttpAppIoNotifier $httpAppIo,
    ) {}

    /**
     * @throws HubException sandbox_not_allowed
     */
    public function gateway(PagoPaIntermediaryConfig $config): PagoPaGatewayInterface
    {
        return $this->isSandbox($config) ? $this->sandbox : $this->http;
    }

    /**
     * @throws HubException sandbox_not_allowed
     */
    public function appIo(PagoPaIntermediaryConfig $config): AppIoNotifierInterface
    {
        return $this->isSandbox($config) ? $this->sandboxAppIo : $this->httpAppIo;
    }

    private function isSandbox(PagoPaIntermediaryConfig $config): bool
    {
        if ($config->provider !== PagoPaProvider::Sandbox) {
            return false;
        }

        if (app()->isProduction()) {
            throw HubException::because('sandbox_not_allowed');
        }

        return true;
    }
}
