<?php

declare(strict_types=1);

namespace Modules\AiOrchestrator\Application\Validators;

use Modules\AiOrchestrator\Application\Commands\DispatchUnifiedLlmPromptCommand;
use Modules\AiOrchestrator\Domain\Exceptions\AiOrchestratorException;

/**
 * An embedding capability takes texts, a vision capability takes images, every other capability a prompt.
 */
final class DispatchUnifiedLlmPromptValidator
{
    public function validate(DispatchUnifiedLlmPromptCommand $command): void
    {
        if ($command->capability->isEmbedding()) {
            if (array_filter($command->texts, static fn (string $text): bool => trim($text) !== '') === []) {
                throw AiOrchestratorException::because('embedding_input_required');
            }

            return;
        }

        if (trim($command->prompt->userPrompt) === '') {
            throw AiOrchestratorException::because('prompt_required');
        }

        if ($command->capability->needsVision() && $command->prompt->images === []) {
            throw AiOrchestratorException::because('vision_input_required');
        }
    }
}
