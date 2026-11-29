<?php

declare(strict_types=1);

namespace Modules\StatisticalSurveys\Domain\Enums\Concerns;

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
     * Key of the label in the STATSURVEY translation group (seeded by StatisticalSurveysCatalogTranslations).
     */
    public function labelKey(): string
    {
        return 'STATSURVEY.V.'.self::LABEL_GROUP.'.'.$this->value;
    }
}
