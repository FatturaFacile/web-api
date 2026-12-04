<?php

declare(strict_types=1);

namespace Modules\SandboxProvisioning\Application\Jobs;

use Illuminate\Bus\Queueable;
use Illuminate\Contracts\Queue\ShouldQueue;
use Illuminate\Foundation\Bus\Dispatchable;
use Illuminate\Queue\InteractsWithQueue;
use Illuminate\Queue\SerializesModels;
use Modules\SandboxProvisioning\Application\Commands\ProvisionPrePopulatedDemoTenantCommand;
use Modules\SandboxProvisioning\Application\Handlers\CloneTenantToMaskedSandboxHandler;
use Modules\SandboxProvisioning\Application\Handlers\ProvisionPrePopulatedDemoTenantHandler;
use Modules\SandboxProvisioning\Models\SandboxEnvironment;

/**
 * Fills an opened environment in the background, so the evaluator polls the progress instead of holding the request. With the sync queue (local, tests) it
 * runs inline and the environment is ready when the request answers.
 */
final class ProvisionDemoEnvironmentJob implements ShouldQueue
{
    use Dispatchable, InteractsWithQueue, Queueable, SerializesModels;

    public int $timeout = 600;

    public int $tries = 1;

    public function __construct(public readonly string $environmentId) {}

    public function handle(ProvisionPrePopulatedDemoTenantHandler $demo, CloneTenantToMaskedSandboxHandler $clone): void
    {
        $environment = SandboxEnvironment::query()->find($this->environmentId);

        if ($environment === null) {
            return;
        }

        if ($environment->environment_type->isSeeded()) {
            $demo->handle(new ProvisionPrePopulatedDemoTenantCommand($environment->id));

            return;
        }

        $clone->run($environment->id);
    }
}
