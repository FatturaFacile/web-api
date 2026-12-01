<?php

declare(strict_types=1);

namespace Modules\InternationalTaxEngine\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;

/**
 * Sales by Member State of consumption, tax category and rate of an OSS / IOSS return.
 *
 * @property string $oss_return_id
 * @property string $country_iso2
 * @property string $tax_category
 * @property string $vat_rate_applied
 * @property string $taxable_base_eur
 * @property string $vat_amount_eur
 * @property int $invoice_count
 */
final class OssReturnLine extends BaseEnterpriseModel
{
    protected $table = 'tax_engine_oss_return_lines';

    protected function casts(): array
    {
        return ['vat_rate_applied' => 'decimal:3', 'taxable_base_eur' => 'decimal:2', 'vat_amount_eur' => 'decimal:2', 'invoice_count' => 'integer'];
    }
}
