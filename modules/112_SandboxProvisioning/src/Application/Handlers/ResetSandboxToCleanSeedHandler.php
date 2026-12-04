<?php

declare(strict_types=1);

namespace Modules\SandboxProvisioning\Application\Handlers;

use Illuminate\Support\Facades\DB;
use Modules\SandboxProvisioning\Application\Commands\ResetSandboxToCleanSeedCommand;
use Modules\SandboxProvisioning\Application\Services\SandboxPopulator;
use Modules\SandboxProvisioning\Application\Services\SandboxTeardown;
use Modules\SandboxProvisioning\Domain\Exceptions\SandboxException;
use Modules\SandboxProvisioning\Models\DemoSeedBlueprint;
use Modules\SandboxProvisioning\Models\SandboxEnvironment;

/**
 * Wipes what changed in a sandbox and restores the initial state without a new login: the tenants, the persona users and the memberships stay (so the
 * session keeps working), the sink-hole log stays (it is evidence), the data tables are emptied and filled again from the template snapshot, or from a fresh
 * masked copy of the source for a staging sandbox. Refused for a tenant that is not the sandbox of the environment, and for an environment that is not alive.
 */
final class ResetSandboxToCleanSeedHandler
{
    public function __construct(private readonly SandboxTeardown $teardown, private readonly SandboxPopulator $populator) {}

    public function handle(ResetSandboxToCleanSeedCommand $command): SandboxEnvironment
    {
        $environment = SandboxEnvironment::query()->findOrFail($command->environmentId);

        if ($command->tenantId !== null && ! in_array($command->tenantId, $environment->tenantIds(), true)) {
            throw SandboxException::notASandbox();
        }

        $environment->validateNotProduction();

        if (! $environment->canReset()) {
            throw SandboxException::cannotReset();
        }

        $startedAt = hrtime(true);

        DB::transaction(function () use ($environment): void {
            $this->teardown->wipeData($environment);

            if ($environment->environment_type->isSeeded()) {
                $blueprint = DemoSeedBlueprint::query()->where('code', $environment->seed_profile_code)->first()
                    ?? throw SandboxException::unknownBlueprint($environment->seed_profile_code);
                $this->populator->populateSeeded($environment, $blueprint, false);
            } else {
                $this->populator->populateClone($environment, false);
            }
        });

        $environment->forceFill([
            'progress_percent' => 100,
            'progress_step' => 'ready',
            'metadata' => [...(array) $environment->metadata, 'last_reset_at' => now()->toIso8601String(), 'last_reset_ms' => (int) ((hrtime(true) - $startedAt) / 1_000_000)],
        ])->save();

        return $environment->refresh();
    }
}
