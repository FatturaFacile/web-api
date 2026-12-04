<?php

declare(strict_types=1);

namespace Modules\ConversationalPortalAiBot\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;

/**
 * Audit record of one tool invocation: what the model asked for, the scope arguments that were stripped, the security context the backend enforced and the outcome. Rows are append-only.
 *
 * @property string $session_id
 * @property string|null $message_id
 * @property string $tool_name
 * @property array<string, mixed>|null $arguments
 * @property list<string>|null $stripped_arguments
 * @property string|null $context_tenant_id
 * @property string|null $context_account_id
 * @property string $party_role
 * @property string $outcome
 * @property int $latency_ms
 * @property string|null $result_hash
 * @property string|null $error
 */
final class AuthenticatedBotToolCall extends BaseEnterpriseModel
{
    protected $table = 'chatbot_tool_audit';

    protected function casts(): array
    {
        return [
            'arguments' => 'array',
            'stripped_arguments' => 'array',
            'latency_ms' => 'integer',
        ];
    }
}
