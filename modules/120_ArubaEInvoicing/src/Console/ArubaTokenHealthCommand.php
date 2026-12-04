<?php

declare(strict_types=1);

namespace Modules\ArubaEInvoicing\Console;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Console\Command;
use Modules\ArubaEInvoicing\Domain\Exceptions\ArubaApiException;
use Modules\ArubaEInvoicing\Infrastructure\ArubaTokenManager;
use Modules\ArubaEInvoicing\Models\ArubaConfiguration;

/**
 * Keeps the tokens of the tenants alive and reports the credentials that Aruba refuses. Authentication is limited to one call per minute and IP:
 * a limit that is reached ends the run quietly, the next run continues.
 */
final class ArubaTokenHealthCommand extends Command
{
    protected $signature = 'aruba:token-health';

    protected $description = 'Renew the Aruba tokens that are about to expire and record the credentials that no longer work';

    public function handle(TenantContext $context, ArubaTokenManager $tokens): int
    {
        $failures = 0;

        $configurations = ArubaConfiguration::withoutGlobalScopes()->where('enabled', true)->whereNotNull('tenant_id')->get();

        foreach ($configurations as $configuration) {
            $tenant = Tenant::query()->find($configuration->tenant_id);

            if ($tenant === null || ! $configuration->hasCredentials() || $configuration->accessTokenIsValid(600)) {
                continue;
            }

            try {
                $context->runWithTenant($tenant, fn () => $tokens->accessToken($configuration));
            } catch (ArubaApiException $e) {
                if ($e->category === ArubaApiException::RateLimited) {
                    $this->warn('Authentication limit reached: the next run continues.');

                    break;
                }

                $configuration->forceFill(['last_error' => mb_substr($e->getMessage(), 0, 500)])->save();
                $failures++;
                $this->error("Tenant {$configuration->tenant_id}: {$e->getMessage()}");
            }
        }

        $this->info("Checked {$configurations->count()} Aruba configurations, {$failures} failed.");

        return self::SUCCESS;
    }
}
