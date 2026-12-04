<?php

declare(strict_types=1);

namespace Modules\Platform\Localization\Customizer\Infrastructure\Persistence;

use Illuminate\Support\Facades\DB;
use Modules\Platform\Localization\Customizer\Domain\Contracts\ITranslationProtectionStrategy;
use Modules\Platform\Localization\Customizer\Domain\Enums\CustomizerLocale;

/**
 * The two tenant layers of the merged bundle: the vertical terminology presets applied to the tenant (weaker) and the tenant
 * overrides (stronger). Statutory texts (HARD_BLOCK) never come from a layer, whatever the rows say.
 */
final class TenantLayerResolver
{
    public function __construct(private readonly ITranslationProtectionStrategy $protection) {}

    /**
     * Texts supplied by the active presets, the most recently applied preset wins.
     *
     * @return array<string, string>
     */
    public function presetEntries(string $tenantId, CustomizerLocale $locale): array
    {
        $applied = DB::table('tenant_applied_presets')
            ->where('tenant_id', $tenantId)
            ->whereNull('rolled_back_at')
            ->orderBy('applied_at')
            ->get(['preset_id', 'applied_keys_json']);

        if ($applied->isEmpty()) {
            return [];
        }

        $dictionaries = DB::table('vertical_terminology_presets')
            ->whereIn('id', $applied->pluck('preset_id')->all())
            ->pluck('locale_dictionaries_json', 'id');

        $entries = [];

        foreach ($applied as $row) {
            $dictionary = $this->decode($dictionaries[$row->preset_id] ?? null)[$locale->value] ?? [];
            $keys = $this->decode($row->applied_keys_json)[$locale->value] ?? [];

            foreach ($keys as $key) {
                if (isset($dictionary[$key]) && is_string($dictionary[$key])) {
                    $entries[$key] = $dictionary[$key];
                }
            }
        }

        return $this->withoutStatutory($entries);
    }

    /**
     * @return array<string, string>
     */
    public function overrideEntries(string $tenantId, CustomizerLocale $locale): array
    {
        $entries = DB::table('tenant_translation_overrides')
            ->where('tenant_id', $tenantId)
            ->where('locale_code', $locale->value)
            ->pluck('custom_tenant_value', 'resource_key')
            ->map(static fn (mixed $value): string => (string) $value)
            ->all();

        return $this->withoutStatutory($entries);
    }

    /**
     * @param  array<string, string>  $entries
     * @return array<string, string>
     */
    private function withoutStatutory(array $entries): array
    {
        if ($entries === []) {
            return [];
        }

        foreach ($this->protection->decideMany(array_map('strval', array_keys($entries))) as $key => $decision) {
            if ($decision->blocks()) {
                unset($entries[$key]);
            }
        }

        return $entries;
    }

    /**
     * @return array<string, mixed>
     */
    private function decode(mixed $json): array
    {
        if (is_array($json)) {
            return $json;
        }

        $decoded = is_string($json) ? json_decode($json, true) : null;

        return is_array($decoded) ? $decoded : [];
    }
}
