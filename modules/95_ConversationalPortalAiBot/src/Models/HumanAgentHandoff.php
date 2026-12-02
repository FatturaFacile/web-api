<?php

declare(strict_types=1);

namespace Modules\ConversationalPortalAiBot\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Support\Carbon;

/**
 * Escalation of a session to the customer care queue, with the structured summary the operator reads before answering.
 *
 * @property string $session_id
 * @property string $trigger_reason
 * @property string $status
 * @property string $priority
 * @property string $queue
 * @property string|null $assigned_user_id
 * @property string|null $helpdesk_ticket_id
 * @property float|null $sentiment_score
 * @property array<string, mixed>|null $summary
 * @property Carbon|null $sla_due_at
 * @property Carbon|null $claimed_at
 * @property Carbon|null $resolved_at
 * @property string|null $resolution_note
 */
final class HumanAgentHandoff extends BaseEnterpriseModel
{
    protected $table = 'human_agent_handoffs';

    protected function casts(): array
    {
        return [
            'sentiment_score' => 'float',
            'summary' => 'array',
            'sla_due_at' => 'datetime',
            'claimed_at' => 'datetime',
            'resolved_at' => 'datetime',
        ];
    }
}
