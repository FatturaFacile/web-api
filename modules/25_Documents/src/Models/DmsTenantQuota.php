<?php

declare(strict_types=1);

namespace Modules\Documents\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;

/**
 * Storage quota of a tenant in bytes (null: unlimited). Without a row the default of `config('dms.quota')` applies.
 *
 * @property ?int $quota_bytes
 */
final class DmsTenantQuota extends BaseEnterpriseModel
{
    protected $table = 'dms_tenant_quotas';

    protected function casts(): array
    {
        return ['quota_bytes' => 'integer'];
    }
}
