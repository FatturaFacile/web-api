<?php

declare(strict_types=1);

namespace Modules\AiOrchestrator\Application\Queries;

use Modules\AiOrchestrator\Domain\Enums\AiProvider;
use Modules\AiOrchestrator\Domain\Enums\TaskCapability;

/**
 * Handshake with the provider of a capability. The values of the form (not yet saved) override the stored policy; a blank key means
 * "the stored key". `target` is "primary" or "fallback".
 */
final readonly class TestAiProviderConnectivityQuery
{
    public function __construct(
        public string $tenantId,
        public TaskCapability $capability,
        public string $target = 'primary',
        public ?AiProvider $provider = null,
        public ?string $model = null,
        public ?string $endpointBaseUrl = null,
        public ?string $apiKey = null,
    ) {}
}
