<?php

declare(strict_types=1);

namespace Database\Seeders;

use Database\Seeders\Data\AdrUnCatalogData;
use Modules\DangerousGoods\Models\AdrMixedLoadingRule;
use Modules\DangerousGoods\Models\AdrUnCatalogEntry;

/**
 * Global reference data of the dangerous goods module (Mod 236): the starter ADR UN catalogue and the mixed loading rules. Idempotent: an entry is matched by
 * its catalogue key, a rule by its pair of classes and its source. The values are reference values to be checked by the dangerous goods safety adviser.
 */
final class AdrUnCatalogSeeder extends GlobalDataSeeder
{
    protected function seedGlobalData(): void
    {
        foreach (AdrUnCatalogData::entries() as $entry) {
            AdrUnCatalogEntry::query()->withoutGlobalScopes()->updateOrCreate(
                ['tenant_id' => null, 'catalog_key' => $entry['catalog_key']],
                $entry,
            );
        }

        foreach (AdrUnCatalogData::mixedLoadingRules() as $rule) {
            AdrMixedLoadingRule::query()->withoutGlobalScopes()->updateOrCreate(
                ['tenant_id' => null, 'class_a' => $rule['class_a'], 'class_b' => $rule['class_b'], 'source' => $rule['source']],
                $rule,
            );
        }
    }
}
