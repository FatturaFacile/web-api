<?php

declare(strict_types=1);

namespace Modules\PosTerminal\Http\Resources;

use App\Models\PosSession;
use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\PosTerminal\Domain\Enums\OrderStatus;
use Modules\PosTerminal\Domain\Enums\SessionStatus;
use Modules\PosTerminal\Domain\Services\PosMoney;
use Modules\PosTerminal\Models\PosOrder;

/**
 * The expected cash, the counted cash and the difference only appear once the session is closed: until then the count stays blind.
 *
 * @mixin PosSession
 */
final class PosSessionResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $final = in_array((string) $this->status, [SessionStatus::CLOSED->value, SessionStatus::POSTED_TO_GL->value], true);
        $data = [
            'id' => (string) $this->id,
            'pos_terminal_id' => (string) $this->pos_terminal_id,
            'cashier_user_id' => (string) $this->user_id,
            'opened_at' => $this->opened_at->toIso8601String(),
            'closed_at' => $this->closed_at?->toIso8601String(),
            'opening_cash_float' => PosMoney::norm((string) $this->getRawOriginal('opening_float')),
            'status' => (string) $this->status,
            'notes' => $this->notes,
            'orders_count' => PosOrder::query()->where('pos_session_id', $this->id)->whereIn('status', [OrderStatus::PAID->value, OrderStatus::INVOICED->value])->count(),
            'total_sales' => PosMoney::norm((string) $this->getRawOriginal('total_sales')),
            'journal_entry_id' => $this->journal_entry_id,
        ];

        if ($final) {
            $data['expected_closing_cash'] = PosMoney::norm((string) $this->getRawOriginal('expected_cash'));
            $data['counted_closing_cash'] = PosMoney::norm((string) $this->getRawOriginal('closing_cash'));
            $data['cash_difference_amount'] = PosMoney::norm((string) $this->getRawOriginal('cash_difference'));
        }

        return $data;
    }
}
