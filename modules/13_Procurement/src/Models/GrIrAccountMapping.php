<?php

declare(strict_types=1);

namespace Modules\Procurement\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Enterprise\MultiTenant\Concerns\AllowsGlobalRecords;

/**
 * The accounts of the GR/IR period closing for an accounting standard: the clearing account that goods receipts credit
 * and the accrued liability account ("fatture da ricevere" under OIC, passive Rechnungsabgrenzung under OR / Swiss GAAP
 * FER) it is moved to at the period end. A row without tenant is the default of the standard; a row of the tenant wins.
 *
 * @property string $id
 * @property string|null $tenant_id
 * @property string $accounting_standard
 * @property string $clearing_account_code
 * @property string $clearing_account_name
 * @property string $accrued_account_code
 * @property string $accrued_account_name
 * @property bool $is_active
 */
final class GrIrAccountMapping extends BaseEnterpriseModel
{
    use AllowsGlobalRecords;

    protected $table = 'grir_account_mappings';

    /**
     * @return array<string, string>
     */
    protected function casts(): array
    {
        return ['is_active' => 'boolean'];
    }
}
