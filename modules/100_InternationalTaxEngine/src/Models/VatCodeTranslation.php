<?php

declare(strict_types=1);

namespace Modules\InternationalTaxEngine\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Enterprise\MultiTenant\Concerns\AllowsGlobalRecords;

/**
 * Name, description and mandatory invoice wording of a VAT code in one language (it, de, fr, en).
 *
 * @property string $vat_code_id
 * @property string $locale
 * @property string $name
 * @property string|null $description
 * @property string|null $mandatory_invoice_legal_wording
 */
final class VatCodeTranslation extends BaseEnterpriseModel
{
    use AllowsGlobalRecords;

    protected $table = 'tax_engine_vat_code_translations';
}
