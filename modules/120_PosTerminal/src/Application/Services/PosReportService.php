<?php

declare(strict_types=1);

namespace Modules\PosTerminal\Application\Services;

use App\Models\PosSession;
use App\Models\PosTerminal;
use App\Models\User;
use Modules\PosTerminal\Domain\Enums\OrderStatus;
use Modules\PosTerminal\Domain\Enums\SessionStatus;
use Modules\PosTerminal\Domain\Services\PosMoney;
use Modules\PosTerminal\Models\PosCashMovement;
use Modules\PosTerminal\Models\PosOrder;
use Modules\PosTerminal\Models\PosOrderLine;
use Modules\PosTerminal\Models\PosPaymentLine;

/**
 * X report (real-time totals of an open session, without closing it) and the figures of the Z report: totals by tender, VAT breakdown, cash
 * float and drops, order and parked-order counts. A blind report never carries the expected cash.
 */
final readonly class PosReportService
{
    public function __construct(private PosSessionService $sessions) {}

    /**
     * @return array<string, mixed>
     */
    public function figures(PosSession $session, bool $blind): array
    {
        $settled = [OrderStatus::PAID->value, OrderStatus::INVOICED->value];
        $orders = PosOrder::query()->where('pos_session_id', $session->id)->whereIn('status', $settled);

        $byTender = PosPaymentLine::query()
            ->join('pos_orders', 'pos_orders.id', '=', 'pos_payment_lines.pos_order_id')
            ->where('pos_orders.pos_session_id', $session->id)
            ->whereIn('pos_orders.status', $settled)
            ->whereNull('pos_orders.deleted_at')
            ->whereNull('pos_payment_lines.deleted_at')
            ->groupBy('pos_payment_lines.tender_type')
            ->orderBy('pos_payment_lines.tender_type')
            ->selectRaw('pos_payment_lines.tender_type AS tender_type, SUM(pos_payment_lines.amount) AS amount, COUNT(*) AS count')
            ->toBase()
            ->get()
            ->map(static fn (object $row): array => ['tender_type' => (string) $row->tender_type, 'amount' => PosMoney::norm((string) $row->amount), 'count' => (int) $row->count])
            ->all();

        $vat = PosOrderLine::query()
            ->join('pos_orders', 'pos_orders.id', '=', 'pos_order_lines.pos_order_id')
            ->where('pos_orders.pos_session_id', $session->id)
            ->whereIn('pos_orders.status', $settled)
            ->whereNull('pos_orders.deleted_at')
            ->whereNull('pos_order_lines.deleted_at')
            ->groupBy('pos_order_lines.vat_rate')
            ->selectRaw('pos_order_lines.vat_rate AS rate, SUM(pos_order_lines.net_amount) AS net, SUM(pos_order_lines.vat_amount) AS vat, SUM(pos_order_lines.line_total_gross) AS gross')
            ->toBase()
            ->get()
            ->sortBy(static fn (object $row): float => (float) $row->rate)
            ->map(static fn (object $row): array => ['rate' => PosMoney::norm((string) $row->rate), 'net' => PosMoney::norm((string) $row->net), 'vat' => PosMoney::norm((string) $row->vat), 'gross' => PosMoney::norm((string) $row->gross)])
            ->values()
            ->all();

        $cash = $this->sessions->cashParts($session);
        $cashBlock = $cash + ($blind ? [] : ['expected_closing_cash' => $this->sessions->expectedCash($session)]);

        return [
            'orders_count' => (clone $orders)->count(),
            'invoiced_orders_count' => PosOrder::query()->where('pos_session_id', $session->id)->where('status', OrderStatus::INVOICED->value)->count(),
            'parked_orders_count' => PosOrder::query()->where('pos_session_id', $session->id)->where('status', OrderStatus::PARKED->value)->count(),
            'gross_total' => PosMoney::norm((string) (clone $orders)->sum('total_gross')),
            'net_total' => PosMoney::norm((string) (clone $orders)->sum('subtotal_net')),
            'vat_total' => PosMoney::norm((string) (clone $orders)->sum('total_vat')),
            'rounding_total' => PosMoney::norm((string) (clone $orders)->sum('cash_rounding_adjustment')),
            'by_tender' => $byTender,
            'vat_breakdown' => $vat,
            'cash' => $cashBlock,
        ];
    }

    /**
     * @return array<string, mixed>
     */
    public function xReport(PosSession $session, bool $blind): array
    {
        // While the session is still being counted, the cashier never sees what the drawer should hold.
        $blind = $blind || $session->status === SessionStatus::CLOSING_CONTROL->value;

        return ['generated_at' => now()->toIso8601String(), 'session' => $this->sessionSummary($session)] + $this->figures($session, $blind);
    }

    /**
     * Payload stored with the Z report.
     *
     * @return array<string, mixed>
     */
    public function zPayload(PosSession $session): array
    {
        $terminal = PosTerminal::query()->find($session->pos_terminal_id);
        $cashier = User::query()->find($session->user_id);
        $figures = $this->figures($session, false);
        $figures['cash'] += [
            'counted_closing_cash' => PosMoney::norm((string) $session->getRawOriginal('closing_cash')),
            'cash_difference_amount' => PosMoney::norm((string) $session->getRawOriginal('cash_difference')),
        ];

        return [
            'terminal' => ['id' => (string) $session->pos_terminal_id, 'terminal_code' => $terminal?->terminal_code, 'name' => $terminal?->name, 'jurisdiction' => $terminal?->jurisdiction],
            'cashier' => ['id' => (string) $session->user_id, 'name' => $cashier?->name],
            'opened_at' => $session->opened_at->toIso8601String(),
            'closed_at' => $session->closed_at?->toIso8601String(),
            'cash_movements' => PosCashMovement::query()->where('pos_session_id', $session->id)->orderBy('occurred_at')->get()
                ->map(static fn (PosCashMovement $movement): array => ['type' => $movement->type->value, 'amount' => PosMoney::norm((string) $movement->getRawOriginal('amount')), 'reason' => $movement->reason, 'reference' => $movement->reference, 'occurred_at' => $movement->occurred_at?->toIso8601String()])
                ->all(),
        ] + $figures;
    }

    /**
     * @return array<string, mixed>
     */
    private function sessionSummary(PosSession $session): array
    {
        return [
            'id' => (string) $session->id,
            'pos_terminal_id' => (string) $session->pos_terminal_id,
            'cashier_user_id' => (string) $session->user_id,
            'opened_at' => $session->opened_at->toIso8601String(),
            'status' => (string) $session->status,
        ];
    }
}
