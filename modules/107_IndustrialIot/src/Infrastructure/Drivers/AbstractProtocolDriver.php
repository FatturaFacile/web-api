<?php

declare(strict_types=1);

namespace Modules\IndustrialIot\Infrastructure\Drivers;

use Modules\IndustrialIot\Application\Contracts\IndustrialProtocolDriverInterface;
use Modules\IndustrialIot\Domain\Services\NodeMappingValidator;
use Modules\IndustrialIot\Models\IoTGateway;

/**
 * Shared checks of the protocol adapters: endpoint syntax, node mapping and the credential policy.
 */
abstract class AbstractProtocolDriver implements IndustrialProtocolDriverInterface
{
    /**
     * @return list<string>
     */
    public function configurationIssues(IoTGateway $gateway): array
    {
        $issues = [];

        if (preg_match($this->protocol()->endpointPattern(), $gateway->endpoint_url_or_topic) !== 1) {
            $issues[] = 'endpoint_invalid';
        }

        if (! $this->protocol()->isEncryptedEndpoint($gateway->endpoint_url_or_topic)) {
            $issues[] = 'endpoint_not_encrypted';
        }

        if (! $gateway->hasAuthConfig()) {
            $issues[] = 'auth_not_configured';
        }

        if (NodeMappingValidator::validate($this->protocol(), $gateway->node_mappings ?? []) !== []) {
            $issues[] = 'node_mapping_invalid';
        }

        return $issues;
    }

    protected function node(IoTGateway $gateway, string $key): ?string
    {
        $address = ($gateway->node_mappings ?? [])[$key] ?? null;

        return is_string($address) && $address !== '' ? $address : null;
    }

    /**
     * @param  array<string, scalar|null>  $parameters
     * @return array<string, scalar|null>
     */
    protected function cleanParameters(array $parameters): array
    {
        return array_filter($parameters, static fn (mixed $value): bool => $value !== null && $value !== '');
    }
}
