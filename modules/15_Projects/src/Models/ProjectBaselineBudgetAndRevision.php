<?php

declare(strict_types=1);

namespace Modules\Projects\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Modules\Projects\Enums\ProjectWipMethod;

/**
 * @property string $id
 * @property string $tenant_id
 * @property string $project_id
 * @property int $version_number
 * @property string $contracted_revenue_amount
 * @property string $target_gross_margin_pct
 * @property string $tolerance_pct
 * @property ProjectWipMethod $wip_method
 * @property string $status
 * @property CarbonInterface|null $locked_at
 * @property string|null $created_by
 */
final class ProjectBaselineBudgetAndRevision extends BaseEnterpriseModel
{
    protected $table = 'project_baseline_budgets';

    protected $fillable = [
        'tenant_id',
        'project_id',
        'version_number',
        'contracted_revenue_amount',
        'target_gross_margin_pct',
        'tolerance_pct',
        'wip_method',
        'status',
        'locked_at',
        'created_by',
    ];

    protected function casts(): array
    {
        return [
            'version_number' => 'integer',
            'contracted_revenue_amount' => 'decimal:4',
            'target_gross_margin_pct' => 'decimal:4',
            'tolerance_pct' => 'decimal:4',
            'wip_method' => ProjectWipMethod::class,
            'locked_at' => 'datetime',
        ];
    }

    public function project(): BelongsTo
    {
        return $this->belongsTo(Project::class, 'project_id');
    }

    public function wbsCostLines(): HasMany
    {
        return $this->hasMany(ProjectBaselineWbsCostLine::class, 'baseline_budget_id');
    }

    public function isLocked(): bool
    {
        return $this->locked_at !== null || $this->status === 'locked';
    }
}
