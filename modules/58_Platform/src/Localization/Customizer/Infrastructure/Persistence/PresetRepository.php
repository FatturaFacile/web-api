<?php

declare(strict_types=1);

namespace Modules\Platform\Localization\Customizer\Infrastructure\Persistence;

use Illuminate\Support\Facades\DB;

/**
 * Reads of the terminology presets and of the presets applied to a tenant (decoded JSON columns).
 *
 * @phpstan-type PresetRow array{id: string, vertical_code: string, name_key: string, description_key: string|null, dictionaries: array<string, array<string, string>>, auto_apply: bool, version_hash: string}
 * @phpstan-type ApplicationRow array{id: string, preset_id: string, vertical_code: string, applied_by_user_id: string|null, overwrite: bool, applied: array<string, list<string>>, skipped: array<string, list<string>>, overwritten: array<string, array<string, string>>, preset_version_hash: string, applied_at: string, rolled_back_at: string|null}
 */
final class PresetRepository
{
    /**
     * @return PresetRow|null
     */
    public function findByCode(string $code): ?array
    {
        $row = DB::table('vertical_terminology_presets')->where('vertical_code', strtoupper(trim($code)))->first();

        return $row === null ? null : $this->preset($row);
    }

    /**
     * @return list<PresetRow>
     */
    public function all(): array
    {
        return DB::table('vertical_terminology_presets')->orderBy('vertical_code')->get()->map(fn (object $row): array => $this->preset($row))->all();
    }

    /**
     * The applications of a tenant, newest first; by default only the active ones.
     *
     * @return list<ApplicationRow>
     */
    public function applications(string $tenantId, ?string $verticalCode = null, bool $activeOnly = true): array
    {
        $query = DB::table('tenant_applied_presets')->where('tenant_id', $tenantId)->orderByDesc('applied_at');

        if ($verticalCode !== null) {
            $query->where('vertical_code', strtoupper(trim($verticalCode)));
        }

        if ($activeOnly) {
            $query->whereNull('rolled_back_at');
        }

        return $query->get()->map(fn (object $row): array => [
            'id' => (string) $row->id,
            'preset_id' => (string) $row->preset_id,
            'vertical_code' => (string) $row->vertical_code,
            'applied_by_user_id' => $row->applied_by_user_id === null ? null : (string) $row->applied_by_user_id,
            'overwrite' => (bool) $row->overwrite_manual_overrides,
            'applied' => $this->decode($row->applied_keys_json),
            'skipped' => $this->decode($row->skipped_keys_json),
            'overwritten' => $this->decode($row->overwritten_overrides_json),
            'preset_version_hash' => (string) $row->preset_version_hash,
            'applied_at' => (string) $row->applied_at,
            'rolled_back_at' => $row->rolled_back_at === null ? null : (string) $row->rolled_back_at,
        ])->all();
    }

    /**
     * @return PresetRow
     */
    private function preset(object $row): array
    {
        return [
            'id' => (string) $row->id,
            'vertical_code' => (string) $row->vertical_code,
            'name_key' => (string) $row->name_key,
            'description_key' => $row->description_key === null ? null : (string) $row->description_key,
            'dictionaries' => $this->decode($row->locale_dictionaries_json),
            'auto_apply' => (bool) $row->auto_apply_on_module_activation,
            'version_hash' => (string) $row->version_hash,
        ];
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
