<?php

declare(strict_types=1);

namespace Modules\Platform\Localization\Customizer\Infrastructure\Persistence;

use Illuminate\Database\Query\Builder;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Modules\Platform\Localization\Customizer\Application\Data\OverrideVerdict;

/**
 * Writes and reads of `tenant_translation_overrides`. Every statement carries the tenant id explicitly (the public bundle route and
 * the console have no tenant context), so a row of another tenant can never be touched.
 */
final class OverrideRepository
{
    public function version(string $tenantId, string $locale, string $key, string $value): string
    {
        return hash('sha256', implode("\n", [$tenantId, $locale, $key, $value]));
    }

    /**
     * Saves the accepted verdicts. A text equal to the system default is no override: an existing row is removed instead.
     *
     * @param  list<OverrideVerdict>  $verdicts
     * @return array{saved: list<array{locale: string, key: string}>, reset: list<array{locale: string, key: string}>}
     */
    public function apply(string $tenantId, array $verdicts, ?string $userId, string $source): array
    {
        $saved = [];
        $reset = [];
        $now = now();

        foreach ($verdicts as $verdict) {
            $identity = ['tenant_id' => $tenantId, 'locale_code' => $verdict->locale->value, 'resource_key' => $verdict->key];
            $current = DB::table('tenant_translation_overrides')->where($identity)->first();

            if ($verdict->value === $verdict->defaultValue) {
                if ($current !== null) {
                    DB::table('tenant_translation_overrides')->where($identity)->delete();
                    $reset[] = ['locale' => $verdict->locale->value, 'key' => $verdict->key];
                }

                continue;
            }

            $values = [
                'default_system_value' => $verdict->defaultValue,
                'custom_tenant_value' => $verdict->value,
                'module_scope' => $verdict->moduleScope,
                'source' => $source,
                'updated_by_user_id' => $userId,
                'version_hash' => $this->version($tenantId, $verdict->locale->value, $verdict->key, $verdict->value),
                'updated_at' => $now,
            ];

            if ($current === null) {
                DB::table('tenant_translation_overrides')->insert($identity + $values + ['id' => (string) Str::uuid7(), 'created_at' => $now]);
            } elseif ((string) $current->custom_tenant_value !== $verdict->value) {
                DB::table('tenant_translation_overrides')->where($identity)->update($values);
            } else {
                continue;
            }

            $saved[] = ['locale' => $verdict->locale->value, 'key' => $verdict->key];
        }

        return ['saved' => $saved, 'reset' => $reset];
    }

    /**
     * Removes overrides of one tenant: by keys, by module scope, or all of them. Returns the removed locale/key pairs.
     *
     * @param  list<string>|null  $keys
     * @param  list<string>|null  $locales
     * @return list<array{locale: string, key: string, value: string}>
     */
    public function delete(string $tenantId, ?array $keys, ?array $locales, ?string $moduleScope): array
    {
        $query = $this->scope($tenantId, $keys, $locales, $moduleScope);
        $rows = (clone $query)->get(['locale_code', 'resource_key', 'custom_tenant_value']);

        if ($rows->isEmpty()) {
            return [];
        }

        $query->delete();

        return $rows->map(static fn (object $row): array => ['locale' => (string) $row->locale_code, 'key' => (string) $row->resource_key, 'value' => (string) $row->custom_tenant_value])->all();
    }

    /**
     * The override rows of a tenant for the given locale, keyed by resource key.
     *
     * @param  list<string>|null  $keys
     * @return array<string, object>
     */
    public function rows(string $tenantId, string $locale, ?array $keys = null): array
    {
        $query = DB::table('tenant_translation_overrides')->where('tenant_id', $tenantId)->where('locale_code', $locale);

        if ($keys !== null) {
            $query->whereIn('resource_key', $keys);
        }

        return $query->get()->keyBy('resource_key')->all();
    }

    /**
     * @param  list<string>|null  $keys
     * @param  list<string>|null  $locales
     */
    private function scope(string $tenantId, ?array $keys, ?array $locales, ?string $moduleScope): Builder
    {
        $query = DB::table('tenant_translation_overrides')->where('tenant_id', $tenantId);

        if ($keys !== null) {
            $query->whereIn('resource_key', $keys);
        }

        if ($locales !== null) {
            $query->whereIn('locale_code', $locales);
        }

        if ($moduleScope !== null) {
            $query->where('module_scope', $moduleScope);
        }

        return $query;
    }
}
