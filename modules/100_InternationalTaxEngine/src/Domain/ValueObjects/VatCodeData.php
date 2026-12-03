<?php

declare(strict_types=1);

namespace Modules\InternationalTaxEngine\Domain\ValueObjects;

use Modules\InternationalTaxEngine\Domain\Enums\TaxCategory;

/**
 * A VAT / MWST code with its translated names and the mandatory invoice wording, detached from the persistence layer.
 */
final readonly class VatCodeData
{
    /**
     * @param  array<string, string>  $names  name by locale
     * @param  array<string, string>  $legalWordings  mandatory invoice wording by locale (only the codes that need one)
     */
    public function __construct(
        public string $id,
        public string $code,
        public string $country,
        public TaxCategory $category,
        public int $sortOrder = 0,
        public array $names = [],
        public array $legalWordings = [],
    ) {}

    public function name(string $locale): string
    {
        return $this->names[$locale] ?? $this->names['en'] ?? $this->code;
    }

    public function legalWording(string $locale): ?string
    {
        return $this->legalWordings[$locale] ?? $this->legalWordings['en'] ?? null;
    }
}
