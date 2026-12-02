<?php

declare(strict_types=1);

namespace Modules\PagoPaEbillHub\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;

/**
 * One payment line of a reporting flow. Outcome code 0 is a settled payment, 9 a revoked or stand-in one (no money for it).
 *
 * @property string $fdr_flow_id
 * @property string|null $debt_position_id
 * @property string|null $installment_id
 * @property string $iuv
 * @property string $iur
 * @property int $paid_amount_cents
 * @property string $outcome_code
 * @property Carbon|null $settlement_date
 * @property string $match_status
 */
final class PagoPaFdrFlowItem extends BaseEnterpriseModel
{
    public const string OUTCOME_PAID = '0';

    public const string OUTCOME_REVOKED = '9';

    protected $table = 'pagopa_fdr_flow_items';

    protected function casts(): array
    {
        return ['paid_amount_cents' => 'integer', 'settlement_date' => 'date'];
    }

    /**
     * @return BelongsTo<PagoPaFdrFlow, $this>
     */
    public function flow(): BelongsTo
    {
        return $this->belongsTo(PagoPaFdrFlow::class, 'fdr_flow_id');
    }

    public function isSettled(): bool
    {
        return $this->outcome_code === self::OUTCOME_PAID;
    }
}
