<?php

declare(strict_types=1);

namespace Modules\ConversationalPortalAiBot\Application\Services;

use Modules\ConversationalPortalAiBot\Application\Dto\ToolCall;
use Modules\ConversationalPortalAiBot\Application\Dto\ToolExecution;
use Modules\ConversationalPortalAiBot\Domain\Enums\ToolOutcome;
use Modules\ConversationalPortalAiBot\Domain\ValueObjects\ActorSecurityContext;
use Modules\ConversationalPortalAiBot\Models\AuthenticatedBotToolCall;
use Modules\ConversationalPortalAiBot\Models\CustomerChatSession;
use Throwable;

/**
 * Runs the tool calls of the model under the security context of the authenticated account. The scope of a tool (tenant, account, role) is never an
 * argument: a call that names one is rejected and audited as `denied_injection`, a tool the role may not use is audited as `denied_unauthorized`, and every
 * executed or failed call is audited with a hash of what it returned.
 */
final class ToolExecutionSandbox
{
    private const int ARGUMENT_LOG_LIMIT = 500;

    public function __construct(private readonly BotToolRegistry $registry) {}

    /**
     * @param  array<string, list<string>>|null  $channelMatrix
     */
    public function run(CustomerChatSession $session, ?string $messageId, ActorSecurityContext $actor, ToolCall $call, ?array $channelMatrix = null): ToolExecution
    {
        $tool = $this->registry->find($call->name);

        if ($tool === null || ! in_array($call->name, $this->registry->allowedNames($actor->partyRole, $channelMatrix), true)) {
            $this->audit($session, $messageId, $actor, $call, ToolOutcome::DeniedUnauthorized, [], 0, null, 'Tool not available to the party role.');

            return new ToolExecution($call, ToolOutcome::DeniedUnauthorized, null, 'unauthorized');
        }

        $stripped = $this->scopeArguments($call->arguments);

        if ($stripped !== []) {
            $this->audit($session, $messageId, $actor, $call, ToolOutcome::DeniedInjection, $stripped, 0, null, 'Scope arguments supplied by the model were rejected.');

            return new ToolExecution($call, ToolOutcome::DeniedInjection, null, 'injection');
        }

        $declared = array_keys((array) ($tool->parameters()['properties'] ?? []));
        $arguments = array_intersect_key($call->arguments, array_flip($declared));
        $started = hrtime(true);

        try {
            $result = $tool->execute($actor, $arguments);
        } catch (Throwable $exception) {
            report($exception);
            $this->audit($session, $messageId, $actor, $call, ToolOutcome::Failed, [], $this->elapsed($started), null, mb_substr($exception->getMessage(), 0, 500));

            return new ToolExecution($call, ToolOutcome::Failed, null, 'failed');
        }

        $this->audit($session, $messageId, $actor, $call, ToolOutcome::Executed, [], $this->elapsed($started), hash('sha256', (string) json_encode($result->data)), null);

        return new ToolExecution($call, ToolOutcome::Executed, $result);
    }

    /**
     * Names of the scope arguments the model supplied, at any depth.
     *
     * @param  array<array-key, mixed>  $arguments
     * @return list<string>
     */
    private function scopeArguments(array $arguments): array
    {
        /** @var list<string> $scope */
        $scope = array_map('strtolower', (array) config('portal_chatbot.scope_arguments', []));
        $found = [];

        foreach ($arguments as $key => $value) {
            if (is_string($key) && in_array(strtolower($key), $scope, true)) {
                $found[] = $key;
            }

            if (is_array($value)) {
                $found = [...$found, ...$this->scopeArguments($value)];
            }
        }

        return array_values(array_unique($found));
    }

    /**
     * @param  list<string>  $stripped
     */
    private function audit(CustomerChatSession $session, ?string $messageId, ActorSecurityContext $actor, ToolCall $call, ToolOutcome $outcome, array $stripped, int $latencyMs, ?string $hash, ?string $error): void
    {
        AuthenticatedBotToolCall::query()->create([
            'tenant_id' => $actor->tenantId,
            'session_id' => $session->id,
            'message_id' => $messageId,
            'tool_name' => mb_substr($call->name, 0, 80),
            'arguments' => $this->loggable($call->arguments),
            'stripped_arguments' => $stripped === [] ? null : $stripped,
            'context_tenant_id' => $actor->tenantId,
            'context_account_id' => $actor->accountId,
            'party_role' => $actor->partyRole->value,
            'outcome' => $outcome->value,
            'latency_ms' => $latencyMs,
            'result_hash' => $hash,
            'error' => $error,
        ]);
    }

    /**
     * @param  array<array-key, mixed>  $arguments
     * @return array<array-key, mixed>
     */
    private function loggable(array $arguments): array
    {
        return array_map(
            fn (mixed $value): mixed => is_array($value) ? $this->loggable($value) : (is_string($value) ? mb_substr($value, 0, self::ARGUMENT_LOG_LIMIT) : $value),
            $arguments,
        );
    }

    private function elapsed(int $started): int
    {
        return (int) round((hrtime(true) - $started) / 1_000_000);
    }
}
