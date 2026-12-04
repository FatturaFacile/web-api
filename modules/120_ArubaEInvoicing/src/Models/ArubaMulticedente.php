<?php

declare(strict_types=1);

namespace Modules\ArubaEInvoicing\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;

/**
 * Company linked to the Aruba account (multicedenti / intermediary setups).
 *
 * @property string $aruba_id
 * @property string|null $country_code
 * @property string|null $vat_code
 * @property string|null $description
 * @property string|null $status
 * @property int|null $used_space_kb
 * @property CarbonInterface|null $aruba_created_at
 * @property array<string, mixed>|null $report
 * @property CarbonInterface|null $synced_at
 */
final class ArubaMulticedente extends BaseEnterpriseModel
{
    protected $table = 'aruba_multicedenti';

    protected function casts(): array
    {
        return ['aruba_created_at' => 'datetime', 'synced_at' => 'datetime', 'report' => 'array', 'used_space_kb' => 'integer'];
    }
}
