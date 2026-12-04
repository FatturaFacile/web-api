<?php

declare(strict_types=1);

namespace Modules\PlatformScalability\Console;

use Illuminate\Console\Command;
use Modules\PlatformScalability\Services\StatelessAudit;

/**
 * php artisan scalability:stateless-audit [--strict]: lists where session, cache, queue and files live and fails when one is bound to the container.
 */
final class StatelessAuditCommand extends Command
{
    protected $signature = 'scalability:stateless-audit {--strict : Fail also outside production}';

    protected $description = 'Checks that sessions, cache, queue and file storage are shared services (stateless application containers)';

    public function handle(StatelessAudit $audit): int
    {
        $rows = $audit->run();

        $this->table(['Component', 'Driver', 'Stateless'], array_map(static fn (array $row): array => [$row['component'], $row['driver'], $row['stateless'] ? 'yes' : 'NO'], $rows));

        if ($audit->passes()) {
            return self::SUCCESS;
        }

        $this->warn('At least one component keeps state on the container; use a shared driver (Redis, database, S3) before running several instances.');

        return app()->isProduction() || $this->option('strict') ? self::FAILURE : self::SUCCESS;
    }
}
