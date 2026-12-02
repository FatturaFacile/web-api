<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Enterprise\MultiTenant\Concerns\AllowsGlobalRecords;

/**
 * Catalogue entry of the Agenzia delle Entrate codici tributo with its compilation rules. Global rows (tenant_id null).
 */
final class TaxCode extends BaseEnterpriseModel
{
    use AllowsGlobalRecords;

    protected $table = 'tpc_tax_codes';

    protected function casts(): array
    {
        return [
            'requires_rateazione' => 'boolean',
            'requires_mese' => 'boolean',
            'requires_anno' => 'boolean',
            'requires_codice_ente' => 'boolean',
            'requires_matricola' => 'boolean',
            'allowed_debit' => 'boolean',
            'allowed_credit' => 'boolean',
            'is_ravvedimento_code' => 'boolean',
            'is_active' => 'boolean',
        ];
    }
}
