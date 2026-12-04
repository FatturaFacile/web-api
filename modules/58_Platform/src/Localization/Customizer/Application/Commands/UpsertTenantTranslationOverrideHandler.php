<?php

declare(strict_types=1);

namespace Modules\Platform\Localization\Customizer\Application\Commands;

use Illuminate\Support\Facades\DB;
use Modules\Platform\Localization\Customizer\Application\Data\OverrideVerdict;
use Modules\Platform\Localization\Customizer\Application\Services\OverrideValidator;
use Modules\Platform\Localization\Customizer\Application\Services\TenantTranslationChangePublisher;
use Modules\Platform\Localization\Customizer\Domain\Enums\CustomizerLocale;
use Modules\Platform\Localization\Customizer\Domain\Exceptions\InvalidOverrideException;
use Modules\Platform\Localization\Customizer\Domain\Exceptions\OverrideBatchRejectedException;
use Modules\Platform\Localization\Customizer\Infrastructure\Persistence\OverrideRepository;

final class UpsertTenantTranslationOverrideHandler
{
    public function __construct(
        private readonly OverrideValidator $validator,
        private readonly OverrideRepository $overrides,
        private readonly TenantTranslationChangePublisher $publisher,
    ) {}

    /**
     * @return array{saved: int, reset: int, locales: list<string>, keys: list<string>, bundles: array<string, array{version_hash: string, etag: string}>}
     *
     * @throws OverrideBatchRejectedException when any override is refused (nothing is saved)
     * @throws InvalidOverrideException when a locale code is not one of the five
     */
    public function __invoke(UpsertTenantTranslationOverrideCommand $command): array
    {
        $accepted = [];
        $rejected = [];

        foreach ($command->overrides as $item) {
            $locale = CustomizerLocale::tryFromLoose($item['locale_code']);

            if ($locale === null) {
                throw new InvalidOverrideException($item['resource_key'], $item['locale_code'], 'unsupported_locale');
            }

            $verdict = $this->validator->validate($item['resource_key'], $locale, $item['value'], $command->acknowledgeFiscalWarning);

            if ($verdict->isRejected()) {
                $rejected[] = $verdict->toArray();
            } else {
                $accepted[] = $verdict;
            }
        }

        if ($rejected !== []) {
            throw new OverrideBatchRejectedException($rejected);
        }

        $result = DB::transaction(fn (): array => $this->overrides->apply($command->tenantId, $accepted, $command->userId, $command->source));

        $touched = array_merge($result['saved'], $result['reset']);
        $locales = array_values(array_unique(array_map(static fn (array $pair): string => $pair['locale'], $touched)));
        $keys = array_values(array_unique(array_map(static fn (array $pair): string => $pair['key'], $touched)));

        $bundles = $touched === [] ? [] : $this->publisher->publish(
            $command->tenantId,
            array_map(static fn (string $code): CustomizerLocale => CustomizerLocale::from($code), $locales),
            $keys,
        );

        return ['saved' => count($result['saved']), 'reset' => count($result['reset']), 'locales' => $locales, 'keys' => $keys, 'bundles' => $bundles];
    }

    /**
     * Validates without saving: the dry run of the import and the live check of the editor.
     */
    public function check(string $key, CustomizerLocale $locale, string $value, bool $acknowledgeFiscalWarning): OverrideVerdict
    {
        return $this->validator->validate($key, $locale, $value, $acknowledgeFiscalWarning);
    }
}
