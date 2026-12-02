<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Domain\Enums\Concerns;

/**
 * Backed enum helper: the stored values (validation rules, catalog payloads) and the translation key of a case.
 */
trait HasValues
{
    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }

    /**
     * Key of the label in the UNI translation group (seeded by UniversitySisCatalogTranslations).
     */
    public function labelKey(): string
    {
        return 'UNI.V.'.self::LABEL_GROUP.'.'.$this->value;
    }
}
