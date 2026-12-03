<?php

declare(strict_types=1);

namespace Modules\InternationalTaxEngine\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Enterprise\MultiTenant\Concerns\AllowsGlobalRecords;

/**
 * Name and explanation template of a rule in one language; the explanation tells why the rule matched ({seller}, {ship_to}, {code}, {rate}, {natura}).
 *
 * @property string $rule_id
 * @property string $locale
 * @property string $rule_name
 * @property string $explanation_template
 */
final class TaxDeterminationRuleTranslation extends BaseEnterpriseModel
{
    use AllowsGlobalRecords;

    protected $table = 'tax_engine_rule_translations';
}
