<?php

declare(strict_types=1);

namespace Modules\SandboxProvisioning\Seeding\Domains;

use Illuminate\Support\Facades\DB;
use Modules\SandboxProvisioning\Seeding\Contracts\DemoDomainSeeder;
use Modules\SandboxProvisioning\Seeding\DemoSeedContext;
use Modules\SandboxProvisioning\Seeding\Domains\Support\DemoDb;

/**
 * Branch structure of the Swiss company: the headquarters in Lugano (TI) and the Zurich (ZH) branch registered with its own UID establishment, with the
 * Zurich warehouse and the cost centre of the branch. The invoices of the customers located in the canton of Zurich are issued by the branch.
 */
final class BranchesDemoSeeder implements DemoDomainSeeder
{
    public function code(): string
    {
        return 'branches';
    }

    public function supports(DemoSeedContext $context): bool
    {
        return $context->isSwiss();
    }

    public function seed(DemoSeedContext $context): int
    {
        $profile = (array) ($context->blueprint->company_profile ?? []);
        $branch = (array) ($profile['branch'] ?? []);
        $tenantId = $context->tenantId();
        $hqId = $context->id('branch-hq');
        $zhId = $context->id('branch-zurich');

        $rows = DemoDb::insert($context, 'company_branch_locations', [
            [
                'id' => $hqId,
                'tenant_id' => $tenantId,
                'branch_code' => 'LUG',
                'name' => (string) ($profile['name'] ?? 'Sede'),
                'branch_type' => 'Headquarters_SedeLegale',
                'canton_code' => 'TI',
                'default_language' => 'it',
                'qr_iban' => $context->get('bank.main') !== null ? (string) ($profile['qr_iban'] ?? '') : null,
                'bank_account_id' => $context->get('bank.main'),
                'default_bank_account_id' => $context->get('bank.main'),
                'default_warehouse_id' => $context->id('warehouse-main'),
                'address_street' => 'Via Industria 14',
                'address_city' => (string) ($profile['city'] ?? 'Lugano'),
                'address_postal_code' => '6900',
                'address_country' => 'CH',
                'is_active' => true,
                'is_headquarters' => true,
            ],
            [
                'id' => $zhId,
                'tenant_id' => $tenantId,
                'branch_code' => 'ZRH',
                'name' => (string) ($branch['name'] ?? 'Filiale di Zurigo'),
                'branch_type' => 'RegisteredBranch_SuccursaleZEFIX_UnitaLocaleREA',
                'zefix_branch_uid' => 'CHE-211.874.306',
                'canton_code' => 'ZH',
                'default_language' => 'de',
                'bank_account_id' => $context->get('bank.main'),
                'default_bank_account_id' => $context->get('bank.main'),
                'default_warehouse_id' => $context->id('warehouse-zurich'),
                'address_street' => 'Hardstrasse 201',
                'address_city' => (string) ($branch['city'] ?? 'Zürich'),
                'address_postal_code' => '8005',
                'address_country' => 'CH',
                'is_active' => true,
                'is_headquarters' => false,
            ],
        ]);

        $zhCustomers = [];
        foreach ((array) $context->get('customers', []) as $customer) {
            if ($customer['zip'] >= '8000' && $customer['zip'] < '9000') {
                $zhCustomers[] = $customer['id'];
            }
        }
        $linked = 0;
        foreach ((array) $context->get('sales.invoices', []) as $doc) {
            $branchId = in_array($doc['customer']['id'], $zhCustomers, true) ? $zhId : $hqId;
            $linked += DB::table('invoices')->where('id', $doc['id'])->update(['branch_id' => $branchId]);
        }
        $context->put('branch.zurich', $zhId);

        return $rows + $linked;
    }
}
