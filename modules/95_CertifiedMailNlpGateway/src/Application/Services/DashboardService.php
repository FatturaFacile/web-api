<?php

declare(strict_types=1);

namespace Modules\CertifiedMailNlpGateway\Application\Services;

use Modules\CertifiedMailNlpGateway\Domain\Enums\Direction;
use Modules\CertifiedMailNlpGateway\Domain\Enums\PreservationState;
use Modules\CertifiedMailNlpGateway\Domain\Enums\SignatureStatus;
use Modules\CertifiedMailNlpGateway\Domain\Enums\TriageStatus;
use Modules\CertifiedMailNlpGateway\Domain\Enums\UrgencyLevel;
use Modules\CertifiedMailNlpGateway\Models\CertifiedMailAccount;
use Modules\CertifiedMailNlpGateway\Models\CertifiedMessage;
use Modules\CertifiedMailNlpGateway\Models\ExtractedLegalDeadline;

/**
 * KPIs of the command center: the peremptory deadlines by traffic light, the acts escalated after 24 hours, the acts nobody took charge of, the unverified
 * signatures and the envelopes waiting for the digital preservation.
 */
final class DashboardService
{
    /**
     * @return array<string, mixed>
     */
    public function stats(): array
    {
        $open = ExtractedLegalDeadline::query()->where('status', ExtractedLegalDeadline::OPEN);
        $urgency = [];

        foreach (UrgencyLevel::cases() as $level) {
            $urgency[$level->value] = (clone $open)->where('urgency_level', $level->value)->count();
        }

        $inbound = static fn () => CertifiedMessage::query()->where('direction', Direction::Inbound->value);
        $openTriage = [TriageStatus::Unassigned->value, TriageStatus::Assigned->value, TriageStatus::InProgress->value];

        return [
            'urgency' => $urgency,
            'escalated_over_24h' => $inbound()->where('escalation_level', '>', 0)->whereNull('acknowledged_at')->whereIn('triage_status', $openTriage)->count(),
            'unassigned' => $inbound()->where('triage_status', TriageStatus::Unassigned->value)->count(),
            'unacknowledged' => $inbound()->whereNull('acknowledged_at')->whereIn('triage_status', $openTriage)->count(),
            'unverified_signatures' => $inbound()->where('signature_status', '!=', SignatureStatus::Valid->value)->count(),
            'pending_preservation' => CertifiedMessage::query()->where('preservation_state', PreservationState::Pending->value)->count(),
            'overdue_deadlines' => $urgency[UrgencyLevel::ExpiredBlack->value],
            'accounts' => CertifiedMailAccount::query()->orderBy('name')->get(['id', 'name', 'provider_type', 'connection_status', 'last_sync_at'])
                ->map(static fn (CertifiedMailAccount $account): array => [
                    'id' => (string) $account->getKey(), 'name' => $account->name, 'provider_type' => $account->provider_type->value,
                    'connection_status' => $account->connection_status->value, 'last_sync_at' => $account->last_sync_at?->toIso8601String(),
                ])->all(),
        ];
    }
}
