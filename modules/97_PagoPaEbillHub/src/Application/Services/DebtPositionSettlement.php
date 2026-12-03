<?php

declare(strict_types=1);

namespace Modules\PagoPaEbillHub\Application\Services;

use Modules\PagoPaEbillHub\Domain\Enums\GpdSyncStatus;
use Modules\PagoPaEbillHub\Domain\Enums\InstallmentStatus;
use Modules\PagoPaEbillHub\Domain\Enums\PaymentStatus;
use Modules\PagoPaEbillHub\Models\PagoPaDebtPosition;
use Modules\PagoPaEbillHub\Models\PagoPaInstallment;

/**
 * The payment state of a debt position and of its installments after money arrived (a receipt, or a reporting flow for a payment whose receipt was lost).
 */
final class DebtPositionSettlement
{
    /**
     * A position that was withdrawn or is already settled takes no more money.
     */
    public function canReceive(PagoPaDebtPosition $position): bool
    {
        return $position->gpd_sync_status !== GpdSyncStatus::Cancelled
            && ! in_array($position->payment_status, [PaymentStatus::PaidRt, PaymentStatus::ReconciledFdr, PaymentStatus::Refunded], true);
    }

    /**
     * Adds a collection to the position (and to its installment when the installment IUV was paid) and derives the payment status.
     */
    public function apply(PagoPaDebtPosition $position, ?PagoPaInstallment $installment, int $paidCents): void
    {
        if ($installment !== null) {
            $paid = $installment->paid_amount_cents + $paidCents;
            $installment->forceFill(['paid_amount_cents' => $paid, 'status' => $paid >= $installment->amount_cents ? InstallmentStatus::Paid : InstallmentStatus::Unpaid])->save();
        }

        $total = $position->paid_amount_cents + $paidCents;
        $hasPlan = $position->installments()->exists();
        $settled = $total >= $position->amount_cents
            || ($hasPlan && ! $position->installments()->where('status', '!=', InstallmentStatus::Paid->value)->exists());

        $position->forceFill([
            'paid_amount_cents' => $total,
            'payment_status' => $settled ? PaymentStatus::PaidRt : PaymentStatus::PartiallyPaid,
        ])->save();

        // The whole amount paid with the IUV of the position closes every installment of its plan.
        if ($settled && $installment === null && $hasPlan) {
            $position->installments()->update(['status' => InstallmentStatus::Paid->value]);
        }
    }
}
