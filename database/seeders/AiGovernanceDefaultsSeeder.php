<?php

declare(strict_types=1);

namespace Database\Seeders;

use App\Models\Tenant;
use Illuminate\Database\Seeder;
use Modules\AiGovernance\Application\Services\AiPolicyService;

/**
 * Safe AI governance defaults for every company (Mod 208): strict redaction, human review for accounting, tax and HR, CH and EU regions only, a local
 * model route for every data class and an inactive Swiss region cloud route ready to be activated. New companies receive the same baseline the first time
 * their AI settings or the gateway are used. Idempotent.
 */
final class AiGovernanceDefaultsSeeder extends Seeder
{
    public function run(): void
    {
        $service = app(AiPolicyService::class);

        Tenant::query()->select('id')->orderBy('id')->each(static function (Tenant $tenant) use ($service): void {
            $service->forTenant((string) $tenant->getKey());
        });
    }
}
