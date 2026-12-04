<?php

declare(strict_types=1);

namespace Modules\Platform\Localization\Customizer\Domain\Events;

/**
 * The effective texts of a tenant changed (override saved or reset, preset applied or rolled back, import committed).
 * The dictionary cache is invalidated and the open sessions are told on the private channel of the tenant.
 */
final readonly class TenantTranslationUpdatedDomainEvent
{
    /**
     * @param  list<string>  $localeCodes
     * @param  list<string>  $updatedKeys
     * @param  array<string, string>  $versionHashes  locale code => new version hash of the bundle
     * @param  array<string, string>  $etags  locale code => new ETag
     */
    public function __construct(
        public string $tenantId,
        public array $localeCodes,
        public array $updatedKeys,
        public array $versionHashes,
        public array $etags,
    ) {}
}
