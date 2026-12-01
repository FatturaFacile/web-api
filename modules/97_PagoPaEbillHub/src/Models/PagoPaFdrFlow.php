<?php

declare(strict_types=1);

namespace Modules\PagoPaEbillHub\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Illuminate\Support\Carbon;
use Modules\PagoPaEbillHub\Domain\Enums\FdrStatus;

/**
 * A daily PSP reporting flow (flusso di rendicontazione, FDR): the list of the payments a PSP settles with one cumulative wire (identified by the IUR).
 *
 * @property string $config_id
 * @property string $flow_id
 * @property Carbon $flow_date
 * @property string|null $psp_id
 * @property string|null $psp_name
 * @property string $iur
 * @property Carbon|null $regulation_date
 * @property int $total_payments_count
 * @property int $total_amount_cents
 * @property string|null $raw_payload
 * @property string|null $matched_bank_transaction_id
 * @property FdrStatus $reconciliation_status
 * @property int $discrepancy_cents
 * @property list<array<string, mixed>>|null $discrepancy_notes
 * @property Carbon|null $reconciled_at
 */
final class PagoPaFdrFlow extends BaseEnterpriseModel
{
    protected $table = 'pagopa_fdr_flows';

    /**
     * @var list<string>
     */
    protected $hidden = ['raw_payload'];

    protected function casts(): array
    {
        return [
            'flow_date' => 'date',
            'regulation_date' => 'date',
            'total_payments_count' => 'integer',
            'total_amount_cents' => 'integer',
            'discrepancy_cents' => 'integer',
            'discrepancy_notes' => 'array',
            'reconciliation_status' => FdrStatus::class,
            'reconciled_at' => 'datetime',
        ];
    }

    /**
     * @return HasMany<PagoPaFdrFlowItem, $this>
     */
    public function items(): HasMany
    {
        return $this->hasMany(PagoPaFdrFlowItem::class, 'fdr_flow_id');
    }
}
