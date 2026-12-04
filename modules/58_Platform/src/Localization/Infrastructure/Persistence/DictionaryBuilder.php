<?php

declare(strict_types=1);

namespace Modules\Platform\Localization\Infrastructure\Persistence;

use App\Support\RegionalTranslations;
use Modules\Platform\Localization\Customizer\Domain\Enums\CustomizerLocale;
use Modules\Platform\Localization\Customizer\Infrastructure\Persistence\TenantLayerResolver;
use Modules\Platform\Localization\Domain\ValueObjects\Locale;

/**
 * Builds the complete dictionary of a locale for a tenant by layering the fallback chain from the weakest to the
 * strongest source: system English, system language, regional spelling, system exact locale, the vertical terminology
 * presets applied to the tenant, the tenant legacy overrides (language, then exact locale) and the tenant overrides of the
 * customizer. Every key of the system dictionary is therefore present, and a tenant override always wins.
 */
final class DictionaryBuilder
{
    public function __construct(
        private readonly DatabaseTranslationRepository $repository,
        private readonly ?TenantLayerResolver $layers = null,
    ) {}

    /**
     * @return array<string, string>
     */
    public function build(?string $tenantId, Locale $locale): array
    {
        $entries = $this->system($locale);

        if ($tenantId === null) {
            return $entries;
        }

        $code = $this->layers instanceof TenantLayerResolver ? CustomizerLocale::fromDictionaryLocale($locale) : null;

        if ($code instanceof CustomizerLocale) {
            $entries = array_replace($entries, $this->layers->presetEntries($tenantId, $code));
        }

        if ($locale->isRegional()) {
            $entries = array_replace($entries, $this->repository->dictionary($tenantId, $locale->base()->value()));
        }

        $entries = array_replace($entries, $this->repository->dictionary($tenantId, $locale->value()));

        if ($code instanceof CustomizerLocale) {
            $entries = array_replace($entries, $this->layers->overrideEntries($tenantId, $code));
        }

        return $entries;
    }

    /**
     * The dictionary of the system alone: what the official prints and XML use, and the default the editor shows.
     *
     * @return array<string, string>
     */
    public function system(Locale $locale): array
    {
        $base = $locale->base();
        $entries = $this->repository->dictionary(null, 'en');

        if ($base->value() !== 'en') {
            $entries = array_replace($entries, $this->repository->dictionary(null, $base->value()));
        }

        if ($locale->isRegional()) {
            $entries = array_replace(RegionalTranslations::derive($locale->value(), $entries), $this->repository->dictionary(null, $locale->value()));
        }

        return $entries;
    }
}
