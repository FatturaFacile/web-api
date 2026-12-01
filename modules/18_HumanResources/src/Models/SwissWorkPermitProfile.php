<?php

declare(strict_types=1);

namespace Modules\HumanResources\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;

/**
 * Swiss work permit and CH-IT cross-border (Frontalieri) compliance profile.
 *
 * @property Carbon|null $issue_date
 * @property Carbon|null $permit_expiry_date
 * @property Carbon|null $renewal_submitted_at
 * @property Carbon|null $first_cross_border_employment_date
 * @property Carbon|null $weekly_return_last_verified_at
 */
final class SwissWorkPermitProfile extends BaseEnterpriseModel
{
    protected $table = 'swiss_work_permit_profiles';

    protected function casts(): array
    {
        return [
            'permit_number' => 'encrypted',
            'issue_date' => 'date',
            'permit_expiry_date' => 'date',
            'renewal_submitted_at' => 'date',
            'first_cross_border_employment_date' => 'date',
            'weekly_return_confirmed' => 'boolean',
            'weekly_return_last_verified_at' => 'date',
            'remote_work_days_cap_percent' => 'decimal:2',
            'annual_working_days_baseline' => 'integer',
            'remote_work_days_used_ytd' => 'decimal:1',
        ];
    }

    /**
     * @return BelongsTo<Employee, $this>
     */
    public function employee(): BelongsTo
    {
        return $this->belongsTo(Employee::class, 'employee_id');
    }

    public function teleworkPercentageYtd(): float
    {
        $baseline = max(1, (int) $this->annual_working_days_baseline);

        return round(((float) $this->remote_work_days_used_ytd / $baseline) * 100, 2);
    }

    public function teleworkAlertLevel(): string
    {
        $pct = $this->teleworkPercentageYtd();
        $cap = (float) ($this->remote_work_days_cap_percent ?: 25.0);
        if ($pct >= $cap) {
            return 'critical';
        }
        if ($pct >= 20.0) {
            return 'warning';
        }

        return 'ok';
    }
}
