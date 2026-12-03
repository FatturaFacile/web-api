<?php

declare(strict_types=1);

namespace Modules\PlatformScalability\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Enterprise\MultiTenant\Concerns\AllowsGlobalRecords;

/**
 * Limits of a plan code. A row without tenant is the plan every tenant on that code gets; a row of a tenant overrides it for that tenant only.
 *
 * @property string $plan_code
 * @property int $api_requests_per_minute
 * @property int $api_requests_per_user_per_minute
 * @property int $concurrent_heavy_jobs
 * @property int $max_batch_rows
 * @property int $max_payload_kb
 * @property int $max_export_rows
 */
final class ScalePlan extends BaseEnterpriseModel
{
    use AllowsGlobalRecords;

    protected $table = 'scale_plans';

    protected function casts(): array
    {
        return [
            'api_requests_per_minute' => 'integer',
            'api_requests_per_user_per_minute' => 'integer',
            'concurrent_heavy_jobs' => 'integer',
            'max_batch_rows' => 'integer',
            'max_payload_kb' => 'integer',
            'max_export_rows' => 'integer',
        ];
    }
}
