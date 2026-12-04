<?php

declare(strict_types=1);

namespace Modules\SandboxProvisioning\Seeding\Domains;

use Modules\SandboxProvisioning\Seeding\Contracts\DemoDomainSeeder;
use Modules\SandboxProvisioning\Seeding\DemoSeedContext;
use Modules\SandboxProvisioning\Seeding\Domains\Support\DemoLedger;

/**
 * Last domain of every build: numbers the libro giornale progressively in the order of the posting dates per fiscal year and writes the journal number
 * counters, so the cloned company continues the sequence where the history ends.
 */
final class LedgerCloseDemoSeeder implements DemoDomainSeeder
{
    public function code(): string
    {
        return 'ledger_close';
    }

    public function supports(DemoSeedContext $context): bool
    {
        return $context->isSwiss() || $context->isItalian();
    }

    public function seed(DemoSeedContext $context): int
    {
        return DemoLedger::of($context)->finalize();
    }
}
