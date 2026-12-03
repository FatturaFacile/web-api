<?php

declare(strict_types=1);

namespace Modules\AiGovernance\Application\DTOs;

use Modules\AiGovernance\Domain\Enums\ActionCategory;
use Modules\AiGovernance\Domain\Enums\DataSensitivityClass;
use Modules\AiGovernance\Domain\Enums\FeatureCode;

/**
 * Request of a FatturaFacile module to a model through the gateway.
 */
final readonly class AiExecutionRequest
{
    /**
     * @param  list<array{type: string, id: string}>  $subjects  persons of the registry the prompt is about (customer, supplier, employee): an opt-out of any of them stops the request
     */
    public function __construct(
        public string $tenantId,
        public FeatureCode $feature,
        public string $prompt,
        public ?string $userId = null,
        public ?string $departmentId = null,
        public ?string $systemPrompt = null,
        public DataSensitivityClass $sensitivity = DataSensitivityClass::INTERNAL,
        public ?ActionCategory $actionCategory = null,
        public array $subjects = [],
        public int $maxTokens = 1024,
        public float $temperature = 0.2,
        public ?string $correlationId = null,
    ) {}
}
