<?php

declare(strict_types=1);

namespace Modules\SandboxProvisioning\Seeding\Domains;

use Modules\SandboxProvisioning\Seeding\Contracts\DemoDomainSeeder;

/**
 * The domain seeders of a demo build, in dependency order (a seeder may read what an earlier one stored in the context bag).
 */
final class DomainSeederCatalog
{
    /**
     * @return list<class-string<DemoDomainSeeder>>
     */
    public static function classes(): array
    {
        return [
            FoundationDemoSeeder::class,
            ContactsDemoSeeder::class,
            CatalogDemoSeeder::class,
            BankingDemoSeeder::class,
            SalesDemoSeeder::class,
            PurchasingDemoSeeder::class,
            PayrollDemoSeeder::class,
            VatDemoSeeder::class,
            TreasuryDemoSeeder::class,
            BranchesDemoSeeder::class,
            ManufacturingDemoSeeder::class,
            ProjectsDemoSeeder::class,
            SwissQrBillDemoSeeder::class,
            ItalianEInvoiceDemoSeeder::class,
            BankStatementDemoSeeder::class,
            LedgerCloseDemoSeeder::class,
        ];
    }
}
