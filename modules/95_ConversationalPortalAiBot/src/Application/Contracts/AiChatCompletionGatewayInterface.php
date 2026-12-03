<?php

declare(strict_types=1);

namespace Modules\ConversationalPortalAiBot\Application\Contracts;

use Modules\ConversationalPortalAiBot\Application\Dto\ChatCompletionRequest;
use Modules\ConversationalPortalAiBot\Application\Dto\ChatCompletionResult;

/**
 * Chat completion provider (OpenAI, Anthropic, Ollama through the Enterprise AI gateway, or the deterministic offline driver).
 */
interface AiChatCompletionGatewayInterface
{
    public function complete(ChatCompletionRequest $request): ChatCompletionResult;
}
