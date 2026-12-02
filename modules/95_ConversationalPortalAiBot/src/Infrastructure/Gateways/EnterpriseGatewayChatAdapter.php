<?php

declare(strict_types=1);

namespace Modules\ConversationalPortalAiBot\Infrastructure\Gateways;

use Enterprise\AiGateway\Contracts\EnterpriseAiGatewayInterface;
use Enterprise\AiGateway\DTOs\AiRequest;
use Modules\ConversationalPortalAiBot\Application\Contracts\AiChatCompletionGatewayInterface;
use Modules\ConversationalPortalAiBot\Application\Dto\ChatCompletionRequest;
use Modules\ConversationalPortalAiBot\Application\Dto\ChatCompletionResult;
use Modules\ConversationalPortalAiBot\Application\Dto\ToolCall;

/**
 * Chat completion through the Enterprise AI gateway of the tenant (OpenAI, Anthropic, Ollama, ... as configured there, with the consent and provider
 * guard the gateway applies). The tool results are handed to the model as data; the answer is still verified by the output guardrail.
 */
final readonly class EnterpriseGatewayChatAdapter implements AiChatCompletionGatewayInterface
{
    public function __construct(private EnterpriseAiGatewayInterface $gateway) {}

    public function complete(ChatCompletionRequest $request): ChatCompletionResult
    {
        $system = $request->systemPrompt.($request->strictGrounding
            ? "\nSTRICT GROUNDING: quote only amounts, percentages, quantities and statuses that appear verbatim in the tool results. If a figure is not there, say you cannot confirm it."
            : '');

        $response = $this->gateway->predict(new AiRequest(
            taskType: 'chat_completion',
            payload: [
                'system' => $system,
                'messages' => $request->messages,
                'tools' => $request->tools,
                'tool_results' => array_map(static fn (array $entry): array => ['tool' => $entry['call']->name, 'data' => $entry['result']->data], $request->toolResults),
                'locale' => $request->locale(),
            ],
            tenantId: $request->actor->tenantId,
            resourceType: 'chatbot_session',
        ));

        if (! $response->success) {
            throw new \RuntimeException($response->errorMessage ?? 'The AI gateway returned no answer.');
        }

        $calls = [];

        foreach ((array) ($response->data['tool_calls'] ?? []) as $call) {
            if (is_array($call) && is_string($call['name'] ?? null)) {
                $calls[] = new ToolCall($call['name'], is_array($call['arguments'] ?? null) ? $call['arguments'] : []);
            }
        }

        $usage = (array) ($response->data['usage'] ?? []);

        return new ChatCompletionResult(
            $calls === [] ? $response->content : null,
            $calls,
            (int) ($usage['input_tokens'] ?? 0),
            (int) ($usage['output_tokens'] ?? 0),
            (bool) ($response->data['understood'] ?? true),
            $response->driverUsed,
        );
    }
}
