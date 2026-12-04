<?php

declare(strict_types=1);

namespace Database\Seeders;

use Database\Seeders\SandboxProvisioning\DemoBlueprintCatalog;
use Database\Seeders\SandboxProvisioning\DemoUiContentCatalog;
use Illuminate\Database\Seeder;
use Illuminate\Support\Str;
use Modules\SandboxProvisioning\Models\DemoSeedBlueprint;
use Modules\SandboxProvisioning\Models\DemoUiContent;

/**
 * Reference data of the tenant sandbox and demo provisioning (Mod 105 / Issue #351): the national demo blueprints and every localized text of the demo
 * screens (it, en, de, fr). Idempotent: a second run updates the rows, never duplicates them, and keeps the template snapshot of a blueprint.
 */
class SandboxProvisioningReferenceSeeder extends Seeder
{
    public function run(): void
    {
        foreach (DemoBlueprintCatalog::definitions() as $definition) {
            DemoSeedBlueprint::query()->updateOrCreate(['code' => $definition['code']], [...$definition, 'is_active' => true]);
        }

        foreach (DemoUiContentCatalog::definitions() as $key => $texts) {
            foreach (DemoUiContentCatalog::LOCALES as $index => $locale) {
                DemoUiContent::query()->updateOrCreate(
                    ['content_key' => $key, 'locale' => $locale],
                    ['content_group' => Str::before($key, '.'), 'text' => $texts[$index]],
                );
            }
        }
    }
}
