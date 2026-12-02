<?php

declare(strict_types=1);

namespace Modules\ProjectPortfolio\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Factories\HasFactory;
use Illuminate\Database\Eloquent\Relations\BelongsTo;

final class ProjectBaseline extends BaseEnterpriseModel
{
    use HasFactory;

    protected $table = 'project_baselines';

    /** @var list<string> */
    protected $fillable = [
        'tenant_id',
        'project_id',
        'baseline_number',
        'name',
        'captured_at',
        'captured_by',
        'snapshot_json',
    ];

    /** @return array<string, string> */
    protected function casts(): array
    {
        return [
            'baseline_number' => 'integer',
            'captured_at' => 'datetime',
            'snapshot_json' => 'array',
        ];
    }

    /** @return BelongsTo<Project, $this> */
    public function project(): BelongsTo
    {
        return $this->belongsTo(Project::class, 'project_id');
    }
}
