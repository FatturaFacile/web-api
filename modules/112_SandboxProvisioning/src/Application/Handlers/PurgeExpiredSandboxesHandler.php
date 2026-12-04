<?php

declare(strict_types=1);

namespace Modules\SandboxProvisioning\Application\Handlers;

use Modules\SandboxProvisioning\Application\Commands\PurgeExpiredSandboxesCommand;
use Modules\SandboxProvisioning\Application\Services\SandboxTeardown;
use Modules\SandboxProvisioning\Domain\Enums\EnvironmentStatus;
use Modules\SandboxProvisioning\Models\SandboxEnvironment;
use Throwable;

/**
 * Tears down every environment past its expiry (ExpiresAt <= now, status other than ExpiredPurged): the data, the tenants and the persona users go, the
 * record stays as `expired_purged`. A failing environment is reported and does not stop the others; it is retried by the next run. With an environment id,
 * tears down that one now (manual purge).
 */
final class PurgeExpiredSandboxesHandler
{
    public function __construct(private readonly SandboxTeardown $teardown) {}

    /**
     * @return int environments purged
     */
    public function handle(PurgeExpiredSandboxesCommand $command): int
    {
        $query = SandboxEnvironment::query()->where('status', '!=', EnvironmentStatus::ExpiredPurged->value);

        if ($command->environmentId !== null) {
            $query->whereKey($command->environmentId);
        } else {
            $query->whereNotNull('expires_at')->where('expires_at', '<=', $command->now ?? now());
        }

        $purged = 0;

        foreach ($query->get() as $environment) {
            try {
                $this->teardown->teardown($environment);
                $purged++;
            } catch (Throwable $exception) {
                report($exception);
            }
        }

        return $purged;
    }
}
