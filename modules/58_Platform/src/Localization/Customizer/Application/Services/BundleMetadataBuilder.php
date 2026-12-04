<?php

declare(strict_types=1);

namespace Modules\Platform\Localization\Customizer\Application\Services;

use Modules\Platform\Localization\Customizer\Domain\Contracts\ITranslationProtectionStrategy;
use Modules\Platform\Localization\Customizer\Domain\Enums\CustomizerLocale;
use Modules\Platform\Localization\Customizer\Domain\Services\IcuPlaceholderValidator;
use Modules\Platform\Localization\Customizer\Domain\Services\ModuleScopeResolver;
use Modules\Platform\Localization\Customizer\Infrastructure\Persistence\OverrideRepository;
use Modules\Platform\Localization\Customizer\Infrastructure\Persistence\TenantLayerResolver;

/**
 * The metadata of the bundle for the tenant administrators: for every text the tenant changed (override, preset, legacy
 * customisation) and for every protected text, the system default, the custom value, the protection and the placeholders. The
 * in-context editor reads it to colour the inspected elements; the dictionary explorer reads single keys from the entries endpoint.
 */
final class BundleMetadataBuilder
{
    public function __construct(
        private readonly ITranslationProtectionStrategy $protection,
        private readonly IcuPlaceholderValidator $placeholders,
        private readonly OverrideRepository $overrides,
        private readonly TenantLayerResolver $layers,
    ) {}

    /**
     * @param  array<string, string>  $entries  the merged bundle
     * @param  array<string, string>  $system  the system dictionary alone
     * @return array<string, array<string, mixed>>
     */
    public function build(string $tenantId, CustomizerLocale $locale, array $entries, array $system): array
    {
        $protected = $this->protection->allProtected();
        $overrideRows = $this->overrides->rows($tenantId, $locale->value);
        $presetKeys = $this->layers->presetEntries($tenantId, $locale);

        $keys = [];

        foreach ($entries as $key => $value) {
            if (! array_key_exists($key, $system) || $system[$key] !== $value) {
                $keys[$key] = true;
            }
        }

        foreach (array_keys($protected) as $key) {
            $keys[$key] = true;
        }

        $metadata = [];

        foreach (array_keys($keys) as $key) {
            $key = (string) $key;
            $default = $system[$key] ?? null;
            $effective = $entries[$key] ?? $default;
            $decision = $protected[$key] ?? null;
            $changed = $effective !== null && $effective !== $default;
            $origin = match (true) {
                isset($overrideRows[$key]) => 'override',
                isset($presetKeys[$key]) && $changed => 'preset',
                $changed => 'legacy',
                default => 'system',
            };

            $metadata[$key] = [
                'defaultSystemValue' => $default,
                'customTenantValue' => $changed ? $effective : null,
                'isOverridden' => $changed,
                'origin' => $origin,
                'isFiscalProtected' => $decision !== null,
                'protectionMode' => $decision?->mode?->clientName(),
                'protectionReasonKey' => $decision?->reasonKey,
                'moduleScope' => ModuleScopeResolver::forKey($key),
                'placeholders' => $default === null ? [] : array_column($this->placeholders->placeholders($default), 'token'),
            ];
        }

        return $metadata;
    }
}
