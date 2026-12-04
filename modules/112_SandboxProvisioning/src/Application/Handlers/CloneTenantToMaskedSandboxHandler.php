<?php

declare(strict_types=1);

namespace Modules\SandboxProvisioning\Application\Handlers;

use App\Models\Tenant;
use Modules\SandboxProvisioning\Application\Commands\CloneTenantToMaskedSandboxCommand;
use Modules\SandboxProvisioning\Application\Services\SandboxContext;
use Modules\SandboxProvisioning\Application\Services\SandboxEnvironmentService;
use Modules\SandboxProvisioning\Application\Services\SandboxPopulator;
use Modules\SandboxProvisioning\Application\Services\SandboxTeardown;
use Modules\SandboxProvisioning\Domain\Enums\EnvironmentStatus;
use Modules\SandboxProvisioning\Domain\Exceptions\SandboxException;
use Modules\SandboxProvisioning\Models\SandboxEnvironment;
use Throwable;

/**
 * Clones a production tenant into an isolated staging sandbox. The copy keeps ids, relations, amounts and dates, drops every secret and channel of the
 * source and, with MaskPiiOnClone (the default), anonymises the personal data deterministically. Two steps: open() records the environment and answers at
 * once, run() fills it (queued, so a large tenant does not hold the request).
 */
final class CloneTenantToMaskedSandboxHandler
{
    public function __construct(
        private readonly SandboxEnvironmentService $environments,
        private readonly SandboxPopulator $populator,
        private readonly SandboxTeardown $teardown,
    ) {}

    /**
     * @throws SandboxException when the source is missing or is itself a sandbox
     */
    public function open(CloneTenantToMaskedSandboxCommand $command): SandboxEnvironment
    {
        $source = Tenant::query()->find($command->sourceTenantId);

        if ($source === null || SandboxContext::isSandboxTenant($source)) {
            throw SandboxException::sourceNotCloneable();
        }

        return $this->environments->openClone($command->sourceTenantId, $command->requestedByUserId, $command->maskPiiOnClone, $command->ttlHours, $command->locale);
    }

    public function run(string $environmentId): SandboxEnvironment
    {
        $environment = SandboxEnvironment::query()->findOrFail($environmentId);

        if ($environment->status !== EnvironmentStatus::Provisioning) {
            return $environment;
        }

        $startedAt = hrtime(true);

        try {
            $this->populator->populateClone($environment, true);
            $environment->markReady((int) ((hrtime(true) - $startedAt) / 1_000_000));
        } catch (Throwable $exception) {
            report($exception);
            $environment->markFailed($exception->getMessage());

            try {
                $reason = $environment->failure_reason;
                $this->teardown->teardown($environment);
                $environment->forceFill(['status' => EnvironmentStatus::Failed, 'failure_reason' => $reason, 'purged_at' => null])->save();
            } catch (Throwable $cleanup) {
                report($cleanup);
            }
        }

        return $environment->refresh();
    }

    /**
     * Opens and runs the clone in one call (console, tests).
     */
    public function handle(CloneTenantToMaskedSandboxCommand $command): SandboxEnvironment
    {
        return $this->run($this->open($command)->id);
    }
}
