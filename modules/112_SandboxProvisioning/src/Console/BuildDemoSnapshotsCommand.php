<?php

declare(strict_types=1);

namespace Modules\SandboxProvisioning\Console;

use Illuminate\Console\Command;
use Modules\SandboxProvisioning\Application\Services\DemoTemplateBuilder;
use Modules\SandboxProvisioning\Domain\Enums\EnvironmentType;
use Modules\SandboxProvisioning\Models\DemoSeedBlueprint;
use Throwable;

/**
 * Builds (or refreshes) the template snapshots every demo launch clones, so a one-click provisioning stays well under fifteen seconds. The scheduler runs it
 * weekly with --stale=7, which keeps the twelve months of history ending at most a week ago.
 */
final class BuildDemoSnapshotsCommand extends Command
{
    protected $signature = 'sandbox:build-snapshots {--blueprint= : Build only this blueprint code} {--stale= : Rebuild only the snapshots older than this many days (or missing)}';

    protected $description = 'Build or refresh the template snapshots of the demo blueprints';

    public function handle(DemoTemplateBuilder $builder): int
    {
        $query = DemoSeedBlueprint::query()->where('is_active', true)->where('environment_type', '!=', EnvironmentType::DualHoldingDemoChIt->value)->orderBy('sort_order');

        if (is_string($this->option('blueprint')) && $this->option('blueprint') !== '') {
            $query->where('code', $this->option('blueprint'));
        }

        $stale = $this->option('stale');
        $failed = 0;

        foreach ($query->get() as $blueprint) {
            if (is_numeric($stale) && ! $builder->isStale($blueprint, (int) $stale)) {
                $this->line("{$blueprint->code}: up to date.");

                continue;
            }

            try {
                $built = $builder->build($blueprint);
                $rows = (int) ($built->template_report['rows'] ?? 0);
                $this->info("{$blueprint->code}: built {$rows} rows in {$built->template_build_ms} ms.");
            } catch (Throwable $exception) {
                $failed++;
                report($exception);
                $this->error("{$blueprint->code}: {$exception->getMessage()}");
            }
        }

        return $failed === 0 ? self::SUCCESS : self::FAILURE;
    }
}
