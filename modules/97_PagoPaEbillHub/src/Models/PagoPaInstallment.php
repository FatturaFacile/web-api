<?php

declare(strict_types=1);

namespace Modules\PagoPaEbillHub\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;
use Modules\PagoPaEbillHub\Domain\Enums\InstallmentStatus;

/**
 * One installment (rata) of a debt position: it has its own IUV and notice number and up to five transfers (one per beneficiary account).
 *
 * @property string $debt_position_id
 * @property int $installment_number
 * @property string $iuv
 * @property string $notice_number
 * @property int $amount_cents
 * @property int $paid_amount_cents
 * @property Carbon $due_date
 * @property InstallmentStatus $status
 * @property list<array<string, mixed>>|null $transfer_breakdown
 */
final class PagoPaInstallment extends BaseEnterpriseModel
{
    protected $table = 'pagopa_installments';

    protected function casts(): array
    {
        return [
            'installment_number' => 'integer',
            'amount_cents' => 'integer',
            'paid_amount_cents' => 'integer',
            'due_date' => 'date',
            'status' => InstallmentStatus::class,
            'transfer_breakdown' => 'array',
        ];
    }

    /**
     * @return BelongsTo<PagoPaDebtPosition, $this>
     */
    public function debtPosition(): BelongsTo
    {
        return $this->belongsTo(PagoPaDebtPosition::class, 'debt_position_id');
    }
}
