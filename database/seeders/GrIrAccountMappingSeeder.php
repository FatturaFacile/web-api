<?php

declare(strict_types=1);

namespace Database\Seeders;

use Modules\Procurement\Models\GrIrAccountMapping;

/**
 * Default accounts of the GR/IR month-end closing (Mod 048) per accounting standard, as global rows (tenant_id null): the
 * Swiss OR / Swiss GAAP FER mapping (KMU chart, 2300 passive Rechnungsabgrenzung) and the Italian OIC mapping ("fatture da
 * ricevere"). The values come from config/procurement_grir.php; a company overrides them with a row of its own. Idempotent.
 */
final class GrIrAccountMappingSeeder extends GlobalDataSeeder
{
    protected function seedGlobalData(): void
    {
        /** @var array<string, array<string, string>> $standards */
        $standards = (array) config('procurement_grir.standards', []);

        foreach ($standards as $standard => $accounts) {
            GrIrAccountMapping::withoutGlobalScopes()->updateOrCreate(
                ['tenant_id' => null, 'accounting_standard' => $standard],
                [
                    'clearing_account_code' => $accounts['clearing_account_code'],
                    'clearing_account_name' => $accounts['clearing_account_name'],
                    'accrued_account_code' => $accounts['accrued_account_code'],
                    'accrued_account_name' => $accounts['accrued_account_name'],
                    'is_active' => true,
                ],
            );
        }
    }
}
