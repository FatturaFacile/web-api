<?php

declare(strict_types=1);

namespace Modules\DebtAndLeasing\Application\Services;

use Illuminate\Support\Carbon;
use Modules\DebtAndLeasing\Domain\Enums\InstallmentPaymentStatus;
use Modules\DebtAndLeasing\Domain\Enums\ScheduleOwnerType;
use Modules\DebtAndLeasing\Domain\Exceptions\DebtLeasingException;
use Modules\DebtAndLeasing\Models\AmortizationInstallment;

/**
 * Status of the schedule rows after the posting: bank settlement confirmed (paid) and overdue flagging.
 */
final class InstallmentStatusService
{
    /**
     * @return list<AmortizationInstallment>
     */
    public function schedule(ScheduleOwnerType $ownerType, string $ownerId): array
    {
        return AmortizationInstallment::query()
            ->where('owner_type', $ownerType->value)
            ->where('owner_id', $ownerId)
            ->orderBy('installment_number')
            ->get()
            ->all();
    }

    public function markPaid(ScheduleOwnerType $ownerType, string $ownerId, int $number, string $paidAt, ?string $userId): AmortizationInstallment
    {
        $row = AmortizationInstallment::query()
            ->where('owner_type', $ownerType->value)
            ->where('owner_id', $ownerId)
            ->where('installment_number', $number)
            ->firstOrFail();
        if ($row->payment_status === InstallmentPaymentStatus::PAID) {
            return $row;
        }
        if ($row->payment_status !== InstallmentPaymentStatus::POSTED_TO_LEDGER) {
            throw DebtLeasingException::because('installment_not_posted', ['number' => $number]);
        }
        $row->payment_status = InstallmentPaymentStatus::PAID;
        $row->paid_at = Carbon::parse($paidAt);
        $row->updated_by = $userId;
        $row->save();

        return $row;
    }

    /**
     * Scheduled installments past their due date become overdue.
     */
    public function flagOverdue(string $asOf): int
    {
        return AmortizationInstallment::query()
            ->where('payment_status', InstallmentPaymentStatus::SCHEDULED->value)
            ->whereDate('due_date', '<', $asOf)
            ->update(['payment_status' => InstallmentPaymentStatus::OVERDUE->value]);
    }
}
