<?php

declare(strict_types=1);

namespace Modules\AiOrchestrator\Application\Handlers;

use Modules\AiOrchestrator\Application\Commands\DispatchUnifiedLlmPromptCommand;
use Modules\AiOrchestrator\Application\Validators\DispatchUnifiedLlmPromptValidator;
use Modules\AiOrchestrator\Domain\Contracts\IUnifiedAiOrchestrator;
use Modules\AiOrchestrator\Domain\ValueObjects\AiOrchestrationResult;

/**
 * The gateway of the ERP modules and of the copilot: validates the request and hands it to the orchestrator, which applies the routing
 * policy, the residency and budget rules, the PII guardrail, the cache and the failover.
 */
final readonly class DispatchUnifiedLlmPromptHandler
{
    public function __construct(private IUnifiedAiOrchestrator $orchestrator, private DispatchUnifiedLlmPromptValidator $validator) {}

    public function handle(DispatchUnifiedLlmPromptCommand $command): AiOrchestrationResult
    {
        $this->validator->validate($command);

        if ($command->capability->isEmbedding()) {
            return $this->orchestrator->generateEmbeddings($command->tenantId, $command->userId, $command->texts);
        }

        if ($command->capability->needsVision()) {
            return $this->orchestrator->analyzeVisionDocument($command->tenantId, $command->userId, $command->prompt);
        }

        return $this->orchestrator->generateText($command->tenantId, $command->userId, $command->capability, $command->prompt);
    }
}
