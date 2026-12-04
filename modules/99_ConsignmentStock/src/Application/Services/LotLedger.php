<?php

declare(strict_types=1);

namespace Modules\ConsignmentStock\Application\Services;

use Illuminate\Database\Eloquent\Collection;
use Modules\ConsignmentStock\Domain\Enums\LotStatus;
use Modules\ConsignmentStock\Domain\Exceptions\ConsignmentRuleViolation;
use Modules\ConsignmentStock\Domain\ValueObjects\LotBalance;
use Modules\ConsignmentStock\Models\ConsignmentAndApprovalStockAgreement;
use Modules\ConsignmentStock\Models\ConsignmentStockLotPosition;

/**
 * Keeps the quantities and the status of the lot positions: the open lots of an agreement (oldest delivery first), the FIFO balances and the booking of
 * consumed, returned and expired quantities.
 */
final class LotLedger
{
    private const float EPSILON = 0.00005;

    /**
     * Open lots of the agreement, oldest delivery first (the order of the FIFO allocation).
     *
     * @return Collection<int, ConsignmentStockLotPosition>
     */
    public function openLots(ConsignmentAndApprovalStockAgreement $agreement, ?string $productId = null): Collection
    {
        return ConsignmentStockLotPosition::query()
            ->where('agreement_id', $agreement->id)
            ->whereIn('status', LotStatus::openValues())
            ->where('remaining_open_qty_at_partner', '>', 0)
            ->when($productId !== null, static fn ($query) => $query->where('product_id', $productId))
            ->orderBy('delivery_date')
            ->orderBy('created_at')
            ->orderBy('id')
            ->get();
    }

    /**
     * @param  iterable<ConsignmentStockLotPosition>  $lots
     * @return list<LotBalance>
     */
    public function balances(iterable $lots): array
    {
        $balances = [];

        foreach ($lots as $lot) {
            $balances[] = new LotBalance(
                (string) $lot->id,
                $lot->product_id,
                $lot->delivery_date->toDateString(),
                $lot->remaining_open_qty_at_partner,
                $lot->agreed_unit_price_at_delivery,
                $lot->tax_rate,
                $lot->source_ddt_number,
                $lot->source_ddt_date?->toDateString(),
                $lot->batch_or_serial_number,
            );
        }

        return $balances;
    }

    /** A quantity declared as consumed (and invoiced): the open quantity drops, the lot closes when nothing is left. */
    public function consume(ConsignmentStockLotPosition $lot, float $quantity): void
    {
        $this->assertAvailable($lot, $quantity);

        $remaining = round($lot->remaining_open_qty_at_partner - $quantity, 4);
        $lot->forceFill([
            'consumed_invoiced_qty' => round($lot->consumed_invoiced_qty + $quantity, 4),
            'remaining_open_qty_at_partner' => $remaining,
            'status' => $this->statusFor($lot, $remaining)->value,
            'closed_at' => $remaining <= self::EPSILON ? now() : null,
        ])->save();
    }

    /** A quantity sent back to the main stock. */
    public function giveBack(ConsignmentStockLotPosition $lot, float $quantity): void
    {
        $this->assertAvailable($lot, $quantity);

        $remaining = round($lot->remaining_open_qty_at_partner - $quantity, 4);
        $lot->forceFill([
            'returned_to_main_stock_qty' => round($lot->returned_to_main_stock_qty + $quantity, 4),
            'remaining_open_qty_at_partner' => $remaining,
            'status' => $this->statusFor($lot, $remaining)->value,
            'closed_at' => $remaining <= self::EPSILON ? now() : null,
        ])->save();
    }

    /** The statutory deadline passed: what is still open is invoiced as consumed and the lot is closed as expired. Returns the quantity invoiced. */
    public function expire(ConsignmentStockLotPosition $lot): float
    {
        $quantity = $lot->remaining_open_qty_at_partner;

        $lot->forceFill([
            'consumed_invoiced_qty' => round($lot->consumed_invoiced_qty + $quantity, 4),
            'remaining_open_qty_at_partner' => 0,
            'status' => LotStatus::ExpiredInvoiced->value,
            'closed_at' => now(),
        ])->save();

        return $quantity;
    }

    private function assertAvailable(ConsignmentStockLotPosition $lot, float $quantity): void
    {
        if ($quantity <= 0.0) {
            throw ConsignmentRuleViolation::because('QUANTITY_POSITIVE');
        }

        if ($quantity - $lot->remaining_open_qty_at_partner > self::EPSILON) {
            throw ConsignmentRuleViolation::because('INSUFFICIENT_OPEN_QUANTITY', ['requested' => $quantity, 'available' => $lot->remaining_open_qty_at_partner]);
        }
    }

    private function statusFor(ConsignmentStockLotPosition $lot, float $remaining): LotStatus
    {
        return $remaining <= self::EPSILON ? LotStatus::Closed : LotStatus::PartiallyConsumed;
    }
}
