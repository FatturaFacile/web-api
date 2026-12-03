<?php

declare(strict_types=1);

namespace Modules\AiOrchestrator\Application\Commands;

use Modules\AiOrchestrator\Domain\Enums\AiProvider;
use Modules\AiOrchestrator\Domain\Enums\DataResidencyMode;
use Modules\AiOrchestrator\Domain\Enums\TaskCapability;

/**
 * Sets the routing of one task capability of a company. A null API key keeps the stored key (when the provider did not change), an empty
 * `removeApiKey` flag clears it; the keys are never read back. The budget of the company is set by SetTenantAiBudgetCapCommand.
 */
final readonly class ConfigureTenantAiRoutingPolicyCommand
{
    public function __construct(
        public string $tenantId,
        public ?string $userId,
        public TaskCapability $capability,
        public AiProvider $primaryProvider,
        public string $modelIdentifier,
        public ?AiProvider $fallbackProvider = null,
        public ?string $fallbackModelIdentifier = null,
        public ?string $endpointBaseUrl = null,
        public ?string $apiKey = null,
        public bool $removeApiKey = false,
        public ?string $fallbackEndpointBaseUrl = null,
        public ?string $fallbackApiKey = null,
        public bool $removeFallbackApiKey = false,
        public DataResidencyMode $dataResidencyMode = DataResidencyMode::CloudAllowed,
        public bool $enablePiiScrubbingBeforeCloudCall = true,
        public bool $isActive = true,
    ) {}
}
