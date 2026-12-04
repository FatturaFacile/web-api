<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\TaxPaymentCompliance\Domain\Enums\InstallmentStatus;

/**
 * Provisional installment of a Swiss tax schedule with its QR-bill.

 *
 * @property InstallmentStatus $status
 * @property CarbonInterface|null $due_date
 * @property CarbonInterface|null $payment_date
 * @property array{iban?: string, currency?: string, reference?: string, creditor?: array<string, mixed>}|null $qr_bill_data
 */
final class SwissTaxInstallment extends BaseEnterpriseModel
{
    protected $table = 'tpc_swiss_installments';

    protected function casts(): array
    {
        return [
            'installment_number' => 'integer',
            'due_date' => 'date',
            'billed_amount' => 'decimal:2',
            'paid_amount' => 'decimal:2',
            'payment_date' => 'date',
            'status' => InstallmentStatus::class,
            'qr_bill_data' => 'array',
        ];
    }

    /**
     * @return BelongsTo<SwissTaxInstallmentSchedule, $this>
     */
    public function schedule(): BelongsTo
    {
        return $this->belongsTo(SwissTaxInstallmentSchedule::class, 'schedule_id');
    }
}
