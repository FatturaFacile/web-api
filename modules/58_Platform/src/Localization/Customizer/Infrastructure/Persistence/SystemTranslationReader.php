<?php

declare(strict_types=1);

namespace Modules\Platform\Localization\Customizer\Infrastructure\Persistence;

use Modules\Platform\Localization\Customizer\Domain\Enums\CustomizerLocale;
use Modules\Platform\Localization\Infrastructure\Persistence\DatabaseTranslationRepository;

/**
 * The immutable system text of a key, never the customised one. Official print, PDF and XML generators read the statutory wording
 * here, so a tenant that renamed a fiscal label in the interface (WARN_UI_ONLY) never changes what a document legally says.
 * Resolution order: the exact locale, its language, then English.
 */
final class SystemTranslationReader
{
    public function __construct(private readonly DatabaseTranslationRepository $repository) {}

    public function value(string $key, CustomizerLocale $locale): ?string
    {
        $dictionary = $locale->dictionaryLocale();

        foreach (array_unique([$dictionary->value(), $dictionary->base()->value(), 'en']) as $candidate) {
            $value = $this->repository->find(null, $candidate, $key);

            if ($value !== null) {
                return $value;
            }
        }

        return null;
    }

    /**
     * The system text of a key in every customisable locale.
     *
     * @return array<string, string|null>
     */
    public function valuesByLocale(string $key): array
    {
        $values = [];

        foreach (CustomizerLocale::cases() as $locale) {
            $values[$locale->value] = $this->value($key, $locale);
        }

        return $values;
    }
}
