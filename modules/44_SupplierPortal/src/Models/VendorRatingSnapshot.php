<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;
use Modules\Procurement\Models\Supplier;

/**
 * A computed vendor rating of a supplier for a rolling window: per-KPI value, weight, renormalised weight, data flag and
 * sample, the total score and tier, the change against the previous snapshot and the blocking reasons of the dossier.
 * The row flagged `is_latest` is the current rating of the supplier.
 *
 * @property string $id
 * @property string $tenant_id
 * @property string $supplier_id
 * @property Carbon $period_from
 * @property Carbon $period_to
 * @property string $trigger
 * @property string|null $idempotency_key
 * @property array<string, array{value: ?string, weight: string, effective_weight: ?string, data_available: bool, sample: array<string, int|string|null>}> $kpis
 * @property array<string, string> $weights
 * @property string|null $total_score
 * @property string|null $tier
 * @property string|null $previous_score
 * @property string|null $previous_tier
 * @property string|null $score_delta
 * @property list<array{requirement_id: string, code: string, reason: string}>|null $blocking_reasons
 * @property bool $is_latest
 * @property Carbon $computed_at
 * @property Supplier|null $supplier
 */
final class VendorRatingSnapshot extends BaseEnterpriseModel
{
    protected $table = 'sp_vendor_rating_snapshots';

    /**
     * Flipping the latest flag of older rows is bookkeeping, not a change of the rating.
     *
     * @var list<string>
     */
    protected array $auditExclude = ['is_latest'];

    protected function casts(): array
    {
        return [
            'period_from' => 'date',
            'period_to' => 'date',
            'kpis' => 'array',
            'weights' => 'array',
            'total_score' => 'decimal:2',
            'previous_score' => 'decimal:2',
            'score_delta' => 'decimal:2',
            'blocking_reasons' => 'array',
            'is_latest' => 'boolean',
            'computed_at' => 'datetime',
        ];
    }

    /**
     * @return BelongsTo<Supplier, $this>
     */
    public function supplier(): BelongsTo
    {
        return $this->belongsTo(Supplier::class, 'supplier_id');
    }
}
