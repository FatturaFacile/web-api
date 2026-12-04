<?php

declare(strict_types=1);

namespace Modules\PagoPaEbillHub\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;
use Modules\PagoPaEbillHub\Domain\Enums\ReceiptStatus;

/**
 * A real-time telematic receipt (ricevuta telematica, RT): the proof that a PSP collected the payment of an IUV.
 *
 * @property string $config_id
 * @property string|null $debt_position_id
 * @property string|null $installment_id
 * @property string $iuv
 * @property string|null $notice_number
 * @property string $ccp
 * @property string|null $psp_id
 * @property string|null $psp_name
 * @property string|null $payment_channel
 * @property int $paid_amount_cents
 * @property int $fee_cents
 * @property Carbon $payment_timestamp
 * @property string|null $raw_payload
 * @property string|null $payment_id
 * @property string|null $ledger_entry_id
 * @property ReceiptStatus $reconciliation_status
 */
final class PagoPaRtReceipt extends BaseEnterpriseModel
{
    protected $table = 'pagopa_rt_receipts';

    /**
     * @var list<string>
     */
    protected $hidden = ['raw_payload'];

    protected function casts(): array
    {
        return [
            'paid_amount_cents' => 'integer',
            'fee_cents' => 'integer',
            'payment_timestamp' => 'datetime',
            'reconciliation_status' => ReceiptStatus::class,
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
