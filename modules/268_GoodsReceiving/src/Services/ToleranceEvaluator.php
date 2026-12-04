<?php

declare(strict_types=1);

namespace Modules\GoodsReceiving\Services;

use Modules\GoodsReceiving\Enums\EnforcementMode;
use Modules\GoodsReceiving\Enums\ToleranceStatus;
use Modules\Procurement\Support\Decimal;

/**
 * Delivery tolerance check of one order line (pure calculation, no I/O).
 *
 * cumulative = previously received + received - rejected; variance = (cumulative - ordered) / ordered × 100.
 * Over-delivery: the variance exceeds the over tolerance. Under-delivery counts only for a final delivery (the order line is closed with it):
 * the shortfall exceeds the under tolerance. In `warn` mode the delivery is posted with a warning; in `block_require_buyer_approval` mode it is held
 * until a buyer authorises it, and an authorised blocked line reads `approved_override`.
 */
final class ToleranceEvaluator
{
    /**
     * @return array{status: ToleranceStatus, variance_pct: string}
     */
    public static function evaluate(
        string $ordered,
        string $previouslyReceived,
        string $received,
        string $rejected,
        string $overPct,
        string $underPct,
        EnforcementMode $mode,
        bool $isFinalDelivery,
        bool $authorised = false,
    ): array {
        $cumulative = Decimal::sub(Decimal::add($previouslyReceived, $received, 4), $rejected, 4);
        $variance = Decimal::isPositive($ordered) ? Decimal::percentOf(Decimal::sub($cumulative, $ordered, 4), $ordered, 4) : '0.0000';
        $blocking = $mode === EnforcementMode::BlockRequireBuyerApproval;

        $status = ToleranceStatus::WithinTolerance;

        if (Decimal::cmp($variance, $overPct, 4) > 0) {
            $status = $blocking ? ToleranceStatus::OverToleranceBlocked : ToleranceStatus::OverToleranceWarning;
        } elseif ($isFinalDelivery && Decimal::cmp(Decimal::mul($variance, '-1', 4), $underPct, 4) > 0) {
            $status = $blocking ? ToleranceStatus::UnderToleranceBlocked : ToleranceStatus::UnderToleranceWarning;
        }

        if ($authorised && $status->isBlocked()) {
            $status = ToleranceStatus::ApprovedOverride;
        }

        return ['status' => $status, 'variance_pct' => $variance];
    }
}
