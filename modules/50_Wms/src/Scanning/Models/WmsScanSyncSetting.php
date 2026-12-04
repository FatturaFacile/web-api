<?php

declare(strict_types=1);

namespace Modules\Wms\Scanning\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;

/**
 * The offline synchronisation settings of a company: the conflict policy every terminal follows unless the scanner profile of the
 * device names its own.
 *
 * @property string $id
 * @property string $tenant_id
 * @property string $conflict_policy
 */
final class WmsScanSyncSetting extends BaseEnterpriseModel
{
    protected $table = 'wms_scan_sync_settings';
}
