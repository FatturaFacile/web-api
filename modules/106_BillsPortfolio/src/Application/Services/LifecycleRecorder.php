<?php

declare(strict_types=1);

namespace Modules\BillsPortfolio\Application\Services;

use Modules\BillsPortfolio\Domain\Enums\EffectStatus;
use Modules\BillsPortfolio\Models\EffectLifecycleEvent;
use Modules\BillsPortfolio\Models\PortfolioEffect;

/**
 * Writes the immutable audit trail of the effects.
 */
final class LifecycleRecorder
{
    /**
     * @param  array{amount?: string|null, financials?: array<string, mixed>, journal_entry_id?: string|null, list_id?: string|null, dossier_id?: string|null, notes?: string|null, occurred_at?: string|null}  $details
     */
    public function record(PortfolioEffect $effect, string $eventType, ?EffectStatus $from, EffectStatus $to, ?string $userId, array $details = []): EffectLifecycleEvent
    {
        return EffectLifecycleEvent::query()->create([
            'tenant_id' => $effect->tenant_id,
            'company_id' => $effect->company_id,
            'portfolio_effect_id' => $effect->id,
            'event_type' => $eventType,
            'from_status' => $from?->value,
            'to_status' => $to->value,
            'amount' => $details['amount'] ?? null,
            'financials' => ($details['financials'] ?? []) === [] ? null : $details['financials'],
            'prima_nota_id' => $details['journal_entry_id'] ?? null,
            'bill_discount_list_id' => $details['list_id'] ?? null,
            'protest_dossier_id' => $details['dossier_id'] ?? null,
            'user_id' => $userId,
            'occurred_at' => ($details['occurred_at'] ?? null) !== null ? $details['occurred_at'].' '.now()->format('H:i:s') : now(),
            'notes' => $details['notes'] ?? null,
            'created_by' => $userId,
        ]);
    }

    /** Whether the endorsement of the effect recorded the contingent liability (read back from its endorsement event). */
    public function contingentRecorded(PortfolioEffect $effect): bool
    {
        $event = EffectLifecycleEvent::query()
            ->where('portfolio_effect_id', $effect->id)
            ->where('event_type', 'ENDORSED')
            ->orderByDesc('created_at')
            ->first();

        return $event !== null && (bool) ($event->financials['contingent_memo'] ?? false);
    }
}
