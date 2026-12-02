<?php

declare(strict_types=1);

namespace Modules\HumanResources\Models;

use App\Models\User;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;

/**
 * Tracks a bulk PDF payslip / CU / Lohnausweis split batch.
 *
 * @property array<int, array<string, mixed>>|null $unmatched_pages_report
 */
final class PayslipSplitBatch extends BaseEnterpriseModel
{
    protected $table = 'payslip_split_batches';

    protected function casts(): array
    {
        return [
            'period_year' => 'integer',
            'period_month' => 'integer',
            'total_pages' => 'integer',
            'matched_pages' => 'integer',
            'unmatched_pages' => 'integer',
            'unmatched_pages_report' => 'array',
        ];
    }

    /**
     * @return BelongsTo<User, $this>
     */
    public function uploadedBy(): BelongsTo
    {
        return $this->belongsTo(User::class, 'uploaded_by_user_id');
    }

    /**
     * @return HasMany<EmployeeDocumentDelivery, $this>
     */
    public function deliveries(): HasMany
    {
        return $this->hasMany(EmployeeDocumentDelivery::class, 'batch_id');
    }
}
