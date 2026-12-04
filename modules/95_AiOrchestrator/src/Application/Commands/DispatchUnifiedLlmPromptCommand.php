<?php

declare(strict_types=1);

namespace Modules\AiOrchestrator\Application\Commands;

use Modules\AiOrchestrator\Domain\Enums\TaskCapability;
use Modules\AiOrchestrator\Domain\ValueObjects\AiPrompt;

/**
 * A request of an ERP module (or of the copilot) to the model of a capability. `texts` is the input of an embedding capability.
 */
final readonly class DispatchUnifiedLlmPromptCommand
{
    /**
     * @param  list<string>  $texts
     */
    public function __construct(
        public string $tenantId,
        public ?string $userId,
        public TaskCapability $capability,
        public AiPrompt $prompt,
        public array $texts = [],
    ) {}
}
