<?php

declare(strict_types=1);

namespace Modules\ElectronicsRepair\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Enterprise\MultiTenant\Concerns\AllowsGlobalRecords;
use Modules\ElectronicsRepair\Domain\Enums\DeviceType;

/**
 * Type Allocation Code (the 8 leading digits of an IMEI) naming brand and model. Global rows (tenant_id null) are the shared catalogue; a
 * shop can add the codes of the models it sees at the counter.
 *
 * @property string $tac
 * @property string $brand
 * @property string $model
 * @property DeviceType $device_type
 */
final class TacModel extends BaseEnterpriseModel
{
    use AllowsGlobalRecords;

    protected $table = 'erepair_tac_models';

    protected function casts(): array
    {
        return ['device_type' => DeviceType::class];
    }
}
