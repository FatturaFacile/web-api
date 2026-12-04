<?php

declare(strict_types=1);

namespace Modules\Platform\Localization\Customizer\Application\Queries;

use Modules\Platform\Localization\Customizer\Domain\Enums\CustomizerLocale;

/**
 * The merged bundle of a locale: system dictionary, active vertical presets, tenant overrides, with the fallback chain
 * (it-CH → it-IT → en-US → key). Without a tenant (guest) only the system dictionary.
 */
final readonly class GetMergedTenantTranslationBundleQuery
{
    public function __construct(
        public ?string $tenantId,
        public CustomizerLocale $locale,
        public ?string $sinceVersion = null,
        public ?int $sinceTimestamp = null,
        public bool $includeMetadata = false,
    ) {}

    public function isDelta(): bool
    {
        return ($this->sinceVersion !== null && $this->sinceVersion !== '') || $this->sinceTimestamp !== null;
    }
}
