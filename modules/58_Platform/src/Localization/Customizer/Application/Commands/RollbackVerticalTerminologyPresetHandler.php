<?php

declare(strict_types=1);

namespace Modules\Platform\Localization\Customizer\Application\Commands;

use Illuminate\Support\Facades\DB;
use Modules\Platform\Localization\Customizer\Application\Services\OverrideValidator;
use Modules\Platform\Localization\Customizer\Application\Services\TenantTranslationChangePublisher;
use Modules\Platform\Localization\Customizer\Domain\Enums\CustomizerLocale;
use Modules\Platform\Localization\Customizer\Domain\Exceptions\UnknownPresetException;
use Modules\Platform\Localization\Customizer\Infrastructure\Persistence\OverrideRepository;
use Modules\Platform\Localization\Customizer\Infrastructure\Persistence\PresetRepository;

final class RollbackVerticalTerminologyPresetHandler
{
    public function __construct(
        private readonly PresetRepository $presets,
        private readonly OverrideRepository $overrides,
        private readonly OverrideValidator $validator,
        private readonly TenantTranslationChangePublisher $publisher,
    ) {}

    /**
     * @return array{preset: string, reverted: array<string, int>, restored: array<string, int>, bundles: array<string, array{version_hash: string, etag: string}>}
     *
     * @throws UnknownPresetException when the preset is unknown or not applied
     */
    public function __invoke(RollbackVerticalTerminologyPresetCommand $command): array
    {
        $applications = $this->presets->applications($command->tenantId, $command->presetCode);

        if ($applications === []) {
            throw $this->presets->findByCode($command->presetCode) === null ? UnknownPresetException::code($command->presetCode) : UnknownPresetException::notApplied($command->presetCode);
        }

        $reverted = [];
        $restored = [];
        $touched = [];
        $keys = [];

        DB::transaction(function () use ($command, $applications, &$reverted, &$restored, &$touched, &$keys): void {
            foreach ($applications as $application) {
                DB::table('tenant_applied_presets')->where('id', $application['id'])->update([
                    'rolled_back_at' => now(),
                    'rolled_back_by_user_id' => $command->userId,
                    'updated_at' => now(),
                ]);

                foreach ($application['applied'] as $code => $applied) {
                    $reverted[$code] = ($reverted[$code] ?? 0) + count($applied);
                    $touched[$code] = true;
                    array_push($keys, ...$applied);
                }

                // Manual texts an overwriting application removed come back, unless the tenant wrote the key again meanwhile.
                foreach ($application['overwritten'] as $code => $texts) {
                    $locale = CustomizerLocale::tryFromLoose($code);

                    if ($locale === null) {
                        continue;
                    }

                    $current = $this->overrides->rows($command->tenantId, $locale->value, array_map('strval', array_keys($texts)));
                    $verdicts = [];

                    foreach ($texts as $key => $text) {
                        if (isset($current[$key])) {
                            continue;
                        }

                        $verdict = $this->validator->validate((string) $key, $locale, (string) $text, true);

                        if (! $verdict->isRejected()) {
                            $verdicts[] = $verdict;
                        }
                    }

                    $result = $this->overrides->apply($command->tenantId, $verdicts, $command->userId, 'manual');
                    $restored[$code] = ($restored[$code] ?? 0) + count($result['saved']);
                    $touched[$code] = true;
                }
            }
        });

        $bundles = $this->publisher->publish(
            $command->tenantId,
            array_map(static fn (string $code): CustomizerLocale => CustomizerLocale::from($code), array_keys($touched)),
            array_values(array_unique($keys)),
        );

        return ['preset' => strtoupper(trim($command->presetCode)), 'reverted' => $reverted, 'restored' => $restored, 'bundles' => $bundles];
    }
}
