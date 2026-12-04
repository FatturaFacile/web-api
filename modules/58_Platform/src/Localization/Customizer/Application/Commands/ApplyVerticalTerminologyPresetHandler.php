<?php

declare(strict_types=1);

namespace Modules\Platform\Localization\Customizer\Application\Commands;

use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Modules\Platform\Localization\Customizer\Application\Services\OverrideValidator;
use Modules\Platform\Localization\Customizer\Application\Services\TenantTranslationChangePublisher;
use Modules\Platform\Localization\Customizer\Domain\Enums\CustomizerLocale;
use Modules\Platform\Localization\Customizer\Domain\Exceptions\UnknownPresetException;
use Modules\Platform\Localization\Customizer\Infrastructure\Persistence\OverrideRepository;
use Modules\Platform\Localization\Customizer\Infrastructure\Persistence\PresetRepository;

final class ApplyVerticalTerminologyPresetHandler
{
    public function __construct(
        private readonly PresetRepository $presets,
        private readonly OverrideRepository $overrides,
        private readonly OverrideValidator $validator,
        private readonly TenantTranslationChangePublisher $publisher,
    ) {}

    /**
     * @return array{preset: string, applied: array<string, int>, skipped: array<string, array<string, string>>, overwritten: array<string, int>, bundles: array<string, array{version_hash: string, etag: string}>}
     *
     * @throws UnknownPresetException
     */
    public function __invoke(ApplyVerticalTerminologyPresetCommand $command): array
    {
        $preset = $this->presets->findByCode($command->presetCode) ?? throw UnknownPresetException::code($command->presetCode);

        $applied = [];
        $skipped = [];
        $overwritten = [];
        $touched = [];

        foreach (CustomizerLocale::cases() as $locale) {
            $texts = $preset['dictionaries'][$locale->value] ?? [];

            if ($texts === []) {
                continue;
            }

            $manual = $this->overrides->rows($command->tenantId, $locale->value, array_map('strval', array_keys($texts)));

            foreach ($texts as $key => $value) {
                $verdict = $this->validator->validate((string) $key, $locale, (string) $value, false);

                if ($verdict->isRejected()) {
                    // Statutory and fiscal-label keys, unknown keys and broken placeholders never come from a preset.
                    $skipped[$locale->value][(string) $key] = (string) $verdict->reason;

                    continue;
                }

                if (isset($manual[$key])) {
                    if (! $command->overwriteManualOverrides) {
                        $skipped[$locale->value][(string) $key] = 'manual_override';

                        continue;
                    }

                    $overwritten[$locale->value][(string) $key] = (string) $manual[$key]->custom_tenant_value;
                }

                $applied[$locale->value][] = (string) $key;
            }
        }

        DB::transaction(function () use ($command, $preset, $applied, $skipped, $overwritten, &$touched): void {
            // The manual texts removed now are deleted; the ones removed by an earlier application stay restorable.
            foreach ($overwritten as $code => $texts) {
                $this->overrides->delete($command->tenantId, array_map('strval', array_keys($texts)), [$code], null);
                $touched[$code] = true;
            }

            $restorable = $overwritten;

            // Applying again replaces the previous application.
            foreach ($this->presets->applications($command->tenantId, $preset['vertical_code']) as $previous) {
                foreach ($previous['overwritten'] as $code => $texts) {
                    foreach ($texts as $key => $text) {
                        $restorable[$code][$key] ??= $text;
                    }
                }

                DB::table('tenant_applied_presets')->where('id', $previous['id'])->update(['rolled_back_at' => now(), 'rolled_back_by_user_id' => $command->userId, 'updated_at' => now()]);

                foreach (array_keys($previous['applied']) as $code) {
                    $touched[$code] = true;
                }
            }

            foreach (array_keys($applied) as $code) {
                $touched[$code] = true;
            }

            $now = now();
            DB::table('tenant_applied_presets')->insert([
                'id' => (string) Str::uuid7(),
                'tenant_id' => $command->tenantId,
                'preset_id' => $preset['id'],
                'vertical_code' => $preset['vertical_code'],
                'applied_by_user_id' => $command->userId,
                'overwrite_manual_overrides' => $command->overwriteManualOverrides,
                'applied_keys_json' => json_encode((object) $applied, JSON_UNESCAPED_UNICODE | JSON_THROW_ON_ERROR),
                'skipped_keys_json' => json_encode((object) $skipped, JSON_UNESCAPED_UNICODE | JSON_THROW_ON_ERROR),
                'overwritten_overrides_json' => json_encode((object) $restorable, JSON_UNESCAPED_UNICODE | JSON_THROW_ON_ERROR),
                'preset_version_hash' => $preset['version_hash'],
                'applied_at' => $now,
                'created_at' => $now,
                'updated_at' => $now,
            ]);
        });

        $keys = array_values(array_unique(array_merge(...array_values($applied ?: [[]]))));
        $bundles = $this->publisher->publish(
            $command->tenantId,
            array_map(static fn (string $code): CustomizerLocale => CustomizerLocale::from($code), array_keys($touched)),
            $keys,
        );

        return [
            'preset' => $preset['vertical_code'],
            'applied' => array_map('count', $applied),
            'skipped' => $skipped,
            'overwritten' => array_map('count', $overwritten),
            'bundles' => $bundles,
        ];
    }
}
