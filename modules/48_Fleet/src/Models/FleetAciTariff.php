<?php

declare(strict_types=1);

namespace Modules\Fleet\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Enterprise\MultiTenant\Concerns\AllowsGlobalRecords;

/**
 * ACI tariff (cost per km of the ACI tables) of a make, model and powertrain for a year. Global rows (no tenant) are the shared
 * reference figures; a company records its own rows from the ACI tables and they win over the global ones.
 *
 * @property string $id
 * @property string|null $tenant_id
 * @property string $make
 * @property string|null $model
 * @property string $powertrain_type
 * @property int $tariff_year
 * @property string $tariff_per_km
 * @property string|null $source
 */
final class FleetAciTariff extends BaseEnterpriseModel
{
    use AllowsGlobalRecords;

    /** Make of the global fallback rows that cover any vehicle of a powertrain. */
    public const string GenericMake = '*';

    protected $table = 'fleet_aci_tariffs';

    protected function casts(): array
    {
        return [
            'tariff_year' => 'integer',
            'tariff_per_km' => 'decimal:4',
        ];
    }

    public function isGlobal(): bool
    {
        return $this->tenant_id === null;
    }
}
