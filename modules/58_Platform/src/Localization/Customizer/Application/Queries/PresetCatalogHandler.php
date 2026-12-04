<?php

declare(strict_types=1);

namespace Modules\Platform\Localization\Customizer\Application\Queries;

use Modules\Platform\Localization\Customizer\Application\Services\OverrideValidator;
use Modules\Platform\Localization\Customizer\Domain\Enums\CustomizerLocale;
use Modules\Platform\Localization\Customizer\Domain\Exceptions\UnknownPresetException;
use Modules\Platform\Localization\Customizer\Infrastructure\Persistence\OverrideRepository;
use Modules\Platform\Localization\Customizer\Infrastructure\Persistence\PresetRepository;
use Modules\Platform\Localization\Customizer\Infrastructure\Persistence\TenantBundleCompiler;

/**
 * The preset manager of the administrators: the available vertical terminology packages with their state for the tenant, and the
 * preview diff of what applying one would change.
 */
final class PresetCatalogHandler
{
    public function __construct(
        private readonly PresetRepository $presets,
        private readonly OverrideRepository $overrides,
        private readonly OverrideValidator $validator,
        private readonly TenantBundleCompiler $compiler,
    ) {}

    /**
     * @return list<array<string, mixed>>
     */
    public function list(string $tenantId): array
    {
        $active = [];

        foreach ($this->presets->applications($tenantId) as $application) {
            $active[$application['vertical_code']] ??= $application;
        }

        return array_map(static function (array $preset) use ($active): array {
            $application = $active[$preset['vertical_code']] ?? null;
            $counts = array_map('count', $preset['dictionaries']);

            return [
                'vertical_code' => $preset['vertical_code'],
                'name_key' => $preset['name_key'],
                'description_key' => $preset['description_key'],
                'auto_apply_on_module_activation' => $preset['auto_apply'],
                'version_hash' => $preset['version_hash'],
                'key_counts' => $counts,
                'total_keys' => $counts === [] ? 0 : max($counts),
                'applied' => $application !== null,
                'application' => $application === null ? null : [
                    'id' => $application['id'],
                    'applied_at' => $application['applied_at'],
                    'overwrite_manual_overrides' => $application['overwrite'],
                    'applied_keys' => array_sum(array_map('count', $application['applied'])),
                    'skipped_keys' => array_sum(array_map('count', $application['skipped'])),
                    'outdated' => $application['preset_version_hash'] !== $preset['version_hash'],
                ],
            ];
        }, $this->presets->all());
    }

    /**
     * @return list<array<string, mixed>>
     *
     * @throws UnknownPresetException
     */
    public function preview(string $tenantId, string $presetCode, ?CustomizerLocale $only): array
    {
        $preset = $this->presets->findByCode($presetCode) ?? throw UnknownPresetException::code($presetCode);
        $rows = [];

        foreach ($only instanceof CustomizerLocale ? [$only] : CustomizerLocale::cases() as $locale) {
            $texts = $preset['dictionaries'][$locale->value] ?? [];

            if ($texts === []) {
                continue;
            }

            $current = $this->compiler->compile($tenantId, $locale)['entries'];
            $manual = $this->overrides->rows($tenantId, $locale->value, array_map('strval', array_keys($texts)));

            foreach ($texts as $key => $value) {
                $key = (string) $key;
                $verdict = $this->validator->validate($key, $locale, (string) $value, false);

                $status = match (true) {
                    $verdict->isRejected() => (string) $verdict->reason,
                    isset($manual[$key]) => 'manual_override',
                    ($current[$key] ?? null) === $value => 'unchanged',
                    default => 'will_apply',
                };

                $rows[] = [
                    'resource_key' => $key,
                    'locale_code' => $locale->value,
                    'module_scope' => $verdict->moduleScope,
                    'current_value' => $current[$key] ?? null,
                    'preset_value' => (string) $value,
                    'manual_value' => isset($manual[$key]) ? (string) $manual[$key]->custom_tenant_value : null,
                    'status' => $status,
                ];
            }
        }

        return $rows;
    }
}
