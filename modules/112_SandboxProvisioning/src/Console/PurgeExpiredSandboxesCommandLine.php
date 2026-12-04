<?php

declare(strict_types=1);

namespace Modules\SandboxProvisioning\Console;

use Illuminate\Console\Command;
use Modules\SandboxProvisioning\Application\Commands\PurgeExpiredSandboxesCommand;
use Modules\SandboxProvisioning\Application\Handlers\PurgeExpiredSandboxesHandler;

/**
 * Tears down the sandbox and demo environments past their expiry (scheduled hourly).
 */
final class PurgeExpiredSandboxesCommandLine extends Command
{
    protected $signature = 'sandbox:purge-expired';

    protected $description = 'Tear down the sandbox and demo environments whose expiry has passed';

    public function handle(PurgeExpiredSandboxesHandler $handler): int
    {
        $purged = $handler->handle(new PurgeExpiredSandboxesCommand);
        $this->info("Purged {$purged} expired sandbox environment(s).");

        return self::SUCCESS;
    }
}
