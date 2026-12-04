<?php

declare(strict_types=1);

namespace Modules\Platform\Localization\Customizer\Application\Queries;

use Modules\Platform\Localization\Customizer\Domain\Enums\CustomizerLocale;

/**
 * The dictionary explorer of the administrators: the keys of the system dictionary with the five locales side by side.
 */
final readonly class ListDictionaryEntriesQuery
{
    public function __construct(
        public string $tenantId,
        public ?string $search = null,
        public ?string $key = null,
        public ?string $moduleScope = null,
        public ?CustomizerLocale $locale = null,
        public bool $overriddenOnly = false,
        public bool $fiscalProtected = false,
        public int $page = 1,
        public int $perPage = 50,
    ) {}
}
