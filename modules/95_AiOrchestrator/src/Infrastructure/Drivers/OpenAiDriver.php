<?php

declare(strict_types=1);

namespace Modules\AiOrchestrator\Infrastructure\Drivers;

use Modules\AiOrchestrator\Domain\Enums\AiProvider;

/**
 * OpenAI (chat completions, vision, embeddings) and any OpenAI-compatible gateway or Azure OpenAI resource given as the endpoint.
 */
final class OpenAiDriver extends OpenAiCompatibleDriver
{
    public function provider(): AiProvider
    {
        return AiProvider::OpenAi;
    }
}
