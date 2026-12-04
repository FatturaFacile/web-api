<?php

declare(strict_types=1);

namespace Modules\SandboxProvisioning\Seeding\Contracts;

use Modules\SandboxProvisioning\Seeding\DemoSeedContext;

/**
 * Seeds one business domain of a demo company (chart of accounts, contacts, invoices, payroll...) into the template tenant of a blueprint.
 *
 * Contract:
 * - Deterministic: the same blueprint and the same anchor date produce the same rows. Random-looking values come from $context->random(), ids from $context->id().
 * - Idempotent on a fresh tenant only: the template tenant is built once, empty, and then cloned; a seeder never has to merge with existing rows.
 * - Tenant isolated: every row carries $context->tenantId(); no other tenant is read or written.
 * - Dialect agnostic (SQLite and PostgreSQL): no engine specific SQL.
 * - Never sends anything out: no mail, no SDI/eBill transmission, no HTTP call. A simulated SDI status is written as a row.
 * - Texts stored in the rows (account names, item descriptions, contact names, notes) are domain data in the language of the blueprint.
 */
interface DemoDomainSeeder
{
    /**
     * Stable code of the domain (accounting, contacts, catalog, invoicing, ...). Reported in the build report of the template.
     */
    public function code(): string;

    /**
     * Whether the domain exists for the country of the blueprint (CH, IT).
     */
    public function supports(DemoSeedContext $context): bool;

    /**
     * Writes the rows of the domain. Returns the number of rows written, for the build report.
     */
    public function seed(DemoSeedContext $context): int;
}
