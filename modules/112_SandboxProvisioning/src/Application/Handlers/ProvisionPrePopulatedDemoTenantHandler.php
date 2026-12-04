<?php

declare(strict_types=1);

namespace Modules\SandboxProvisioning\Application\Handlers;

use Modules\SandboxProvisioning\Application\Commands\ProvisionPrePopulatedDemoTenantCommand;
use Modules\SandboxProvisioning\Application\Services\SandboxPopulator;
use Modules\SandboxProvisioning\Application\Services\SandboxTeardown;
use Modules\SandboxProvisioning\Domain\Enums\EnvironmentStatus;
use Modules\SandboxProvisioning\Domain\Exceptions\SandboxException;
use Modules\SandboxProvisioning\Models\DemoSeedBlueprint;
use Modules\SandboxProvisioning\Models\SandboxEnvironment;
use Throwable;

/**
 * Provisions a complete, self-contained demo: the Swiss company, the Italian company or the two-country holding, with its persona users, by cloning the
 * pre-built template snapshots (the provisioning duration is stored on the environment, the target is under fifteen seconds). A failure leaves the
 * environment `failed` with its partial data removed, so the evaluator sees an error instead of waiting forever.
 */
final class ProvisionPrePopulatedDemoTenantHandler
{
    public function __construct(private readonly SandboxPopulator $populator, private readonly SandboxTeardown $teardown) {}

    public function handle(ProvisionPrePopulatedDemoTenantCommand $command): SandboxEnvironment
    {
        $environment = SandboxEnvironment::query()->findOrFail($command->environmentId);

        if ($environment->status !== EnvironmentStatus::Provisioning) {
            return $environment;
        }

        $startedAt = hrtime(true);

        try {
            $blueprint = DemoSeedBlueprint::query()->where('code', $environment->seed_profile_code)->where('is_active', true)->first()
                ?? throw SandboxException::unknownBlueprint($environment->seed_profile_code);

            $this->populator->populateSeeded($environment, $blueprint, true);
            $environment->markReady((int) ((hrtime(true) - $startedAt) / 1_000_000));
        } catch (Throwable $exception) {
            report($exception);
            $environment->markFailed($exception->getMessage());
            $this->discardPartialData($environment);
        }

        return $environment->refresh();
    }

    private function discardPartialData(SandboxEnvironment $environment): void
    {
        try {
            $reason = $environment->failure_reason;
            $this->teardown->teardown($environment);
            $environment->forceFill(['status' => EnvironmentStatus::Failed, 'failure_reason' => $reason, 'purged_at' => null])->save();
        } catch (Throwable $exception) {
            report($exception);
        }
    }
}
