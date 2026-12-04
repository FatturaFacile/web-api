<?php

declare(strict_types=1);

namespace Modules\ArubaEInvoicing\Jobs;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use DateTimeInterface;
use Illuminate\Bus\Queueable;
use Illuminate\Contracts\Queue\ShouldQueue;
use Illuminate\Foundation\Bus\Dispatchable;
use Illuminate\Queue\InteractsWithQueue;
use Illuminate\Queue\SerializesModels;
use Modules\ArubaEInvoicing\Domain\Exceptions\ArubaApiException;
use Modules\ArubaEInvoicing\Models\ArubaConfiguration;

/**
 * Base of the Aruba jobs. They run inside the tenant context and respect the limits of Aruba: a limit that is reached (or an error that a retry can
 * cure) puts the job back in the queue for the time Aruba asked for, instead of consuming its attempts; an error that no retry can cure fails it.
 */
abstract class ArubaTenantJob implements ShouldQueue
{
    use Dispatchable, InteractsWithQueue, Queueable, SerializesModels;

    /** Real failures allowed; releases for rate limits do not count. */
    public int $maxExceptions = 5;

    public int $tries = 0;

    public function __construct(public readonly string $tenantId) {}

    public function retryUntil(): DateTimeInterface
    {
        return now()->addHours(6);
    }

    /**
     * @return list<int>
     */
    public function backoff(): array
    {
        return [60, 120, 300, 600, 1200];
    }

    final public function handle(TenantContext $context): void
    {
        $tenant = Tenant::query()->find($this->tenantId);

        if ($tenant === null) {
            return;
        }

        try {
            $context->runWithTenant($tenant, function () use ($tenant): void {
                $configuration = ArubaConfiguration::query()->where('enabled', true)->first();

                if ($configuration !== null) {
                    $this->run($tenant, $configuration);
                }
            });
        } catch (ArubaApiException $e) {
            if ($e->category === ArubaApiException::RateLimited) {
                $this->release($e->retryAfterSeconds ?? 60);

                return;
            }

            if (! $e->isRetryable()) {
                $this->fail($e);

                return;
            }

            throw $e;
        }
    }

    abstract protected function run(Tenant $tenant, ArubaConfiguration $configuration): void;
}
