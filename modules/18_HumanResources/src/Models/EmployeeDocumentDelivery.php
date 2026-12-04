<?php

declare(strict_types=1);

namespace Modules\HumanResources\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Illuminate\Support\Carbon;

/**
 * Individual encrypted document delivery in an employee's digital vault.
 *
 * @property Carbon|null $published_at
 * @property Carbon|null $viewed_at
 * @property Carbon|null $downloaded_at
 */
final class EmployeeDocumentDelivery extends BaseEnterpriseModel
{
    protected $table = 'employee_document_deliveries';

    protected function casts(): array
    {
        return [
            'period_year' => 'integer',
            'period_month' => 'integer',
            'file_size_bytes' => 'integer',
            'published_at' => 'datetime',
            'viewed_at' => 'datetime',
            'downloaded_at' => 'datetime',
        ];
    }

    /**
     * @return BelongsTo<Employee, $this>
     */
    public function employee(): BelongsTo
    {
        return $this->belongsTo(Employee::class, 'employee_id');
    }

    /**
     * @return BelongsTo<PayslipSplitBatch, $this>
     */
    public function batch(): BelongsTo
    {
        return $this->belongsTo(PayslipSplitBatch::class, 'batch_id');
    }

    /**
     * @return HasMany<EmployeeDocumentAccessLog, $this>
     */
    public function accessLogs(): HasMany
    {
        return $this->hasMany(EmployeeDocumentAccessLog::class, 'delivery_id')->orderByDesc('occurred_at');
    }
}
