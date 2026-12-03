<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Enterprise\MultiTenant\Concerns\AllowsGlobalRecords;

/**
 * Tariff code of a procedure (TARMED, TARDOC, SwissDRG, Italian nomenclature).
 *
 * @property string $system
 * @property string $code
 * @property string $label_key
 * @property string $points
 * @property string|null $fixed_amount
 */
final class ClinicTariffCode extends BaseEnterpriseModel
{
    use AllowsGlobalRecords;

    protected $table = 'clinic_tariff_codes';

    protected function casts(): array
    {
        return [
            'points' => 'decimal:4',
            'fixed_amount' => 'decimal:2',
        ];
    }
}
