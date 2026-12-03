<?php

declare(strict_types=1);

namespace Modules\RmaEngine\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Modules\RmaEngine\Domain\Enums\FiscalCountry;

/**
 * Return policy of a legal entity: return window, warranty length, default restocking fee, default carrier and whether the lot or serial
 * of a returned item must match the original sale (Mod 053).
 *
 * @property string $id
 * @property string|null $tenant_id
 * @property string|null $legal_entity_id
 * @property FiscalCountry $fiscal_country
 * @property int $return_window_days
 * @property int $warranty_months
 * @property string $restocking_fee_percent
 * @property string|null $default_carrier_code
 * @property bool $require_lot_match
 * @property bool $is_active
 */
final class RmaPolicy extends BaseEnterpriseModel
{
    protected $table = 'rma_policies';

    protected function casts(): array
    {
        return [
            'fiscal_country' => FiscalCountry::class,
            'return_window_days' => 'integer',
            'warranty_months' => 'integer',
            'restocking_fee_percent' => 'decimal:2',
            'require_lot_match' => 'boolean',
            'is_active' => 'boolean',
        ];
    }
}
