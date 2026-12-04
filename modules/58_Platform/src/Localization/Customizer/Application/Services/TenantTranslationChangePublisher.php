<?php

declare(strict_types=1);

namespace Modules\Platform\Localization\Customizer\Application\Services;

use Illuminate\Contracts\Events\Dispatcher;
use Modules\Platform\Localization\Customizer\Domain\Enums\CustomizerLocale;
use Modules\Platform\Localization\Customizer\Domain\Events\TenantTranslationUpdatedDomainEvent;
use Modules\Platform\Localization\Customizer\Infrastructure\Persistence\TenantBundleCompiler;
use Modules\Platform\Localization\Domain\Events\TranslationsChanged;

/**
 * What every change of the effective texts of a tenant does afterwards: invalidates the dictionary caches, recompiles the bundles
 * (new version hash and ETag) and announces the change with {@see TenantTranslationUpdatedDomainEvent}, which is broadcast on the
 * private channel of the tenant.
 */
final class TenantTranslationChangePublisher
{
    public function __construct(private readonly Dispatcher $events, private readonly TenantBundleCompiler $compiler) {}

    /**
     * @param  list<CustomizerLocale>  $locales
     * @param  list<string>  $keys
     * @return array<string, array{version_hash: string, etag: string}> per locale code
     */
    public function publish(string $tenantId, array $locales, array $keys): array
    {
        $bundles = [];
        $codes = [];

        foreach ($locales as $locale) {
            if (isset($bundles[$locale->value])) {
                continue;
            }

            $this->events->dispatch(new TranslationsChanged($tenantId, $locale->dictionaryLocale()->value()));
            $compiled = $this->compiler->compile($tenantId, $locale);
            $this->compiler->markInvalidated($tenantId, $locale);

            $bundles[$locale->value] = ['version_hash' => $compiled['version_hash'], 'etag' => '"'.$compiled['version_hash'].'"'];
            $codes[] = $locale->value;
        }

        if ($codes !== []) {
            $this->events->dispatch(new TenantTranslationUpdatedDomainEvent(
                $tenantId,
                $codes,
                array_values(array_unique($keys)),
                array_map(static fn (array $bundle): string => $bundle['version_hash'], $bundles),
                array_map(static fn (array $bundle): string => $bundle['etag'], $bundles),
            ));
        }

        return $bundles;
    }
}
