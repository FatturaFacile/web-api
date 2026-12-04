<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Application\Queries;

use Illuminate\Pagination\LengthAwarePaginator;
use Modules\CollaborationWorkspace\Domain\Enums\CardState;
use Modules\CollaborationWorkspace\Domain\Enums\PlatformType;
use Modules\CollaborationWorkspace\Models\InteractiveApprovalCardDelivery;

/**
 * The delivery log of the approval cards of the company, newest first, filtered by platform, card state, recipient and period.
 */
final class ListApprovalCardDeliveriesQuery
{
    /**
     * @param  array<string, mixed>  $filters  platform_type, card_state, recipient_user_id, from, to
     * @return LengthAwarePaginator<int, InteractiveApprovalCardDelivery>
     */
    public function handle(array $filters, int $perPage): LengthAwarePaginator
    {
        $query = InteractiveApprovalCardDelivery::query()->with('recipient:id,name,email')->orderByDesc('created_at');

        if (isset($filters['platform_type']) && PlatformType::tryFrom((string) $filters['platform_type']) !== null) {
            $query->where('platform_type', (string) $filters['platform_type']);
        }

        if (isset($filters['card_state']) && CardState::tryFrom((string) $filters['card_state']) !== null) {
            $query->where('card_state', (string) $filters['card_state']);
        }

        if (isset($filters['recipient_user_id']) && $filters['recipient_user_id'] !== '') {
            $query->where('recipient_user_id', (string) $filters['recipient_user_id']);
        }

        if (isset($filters['from']) && $filters['from'] !== '') {
            $query->where('created_at', '>=', (string) $filters['from']);
        }

        if (isset($filters['to']) && $filters['to'] !== '') {
            $query->where('created_at', '<=', (string) $filters['to'].' 23:59:59');
        }

        return $query->paginate($perPage);
    }
}
