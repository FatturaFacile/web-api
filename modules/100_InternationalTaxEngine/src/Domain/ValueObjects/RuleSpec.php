<?php

declare(strict_types=1);

namespace Modules\InternationalTaxEngine\Domain\ValueObjects;

use Modules\InternationalTaxEngine\Domain\Enums\RateResolution;

/**
 * A rule of the decision matrix with its translations, detached from the persistence layer.
 */
final readonly class RuleSpec
{
    /**
     * @param  list<string>  $flags  handling flags: split_payment, reverse_charge, intrastat, lipe_excluded, mail_order, oss, ioss
     * @param  array<string, string>  $names  rule name by locale
     * @param  array<string, string>  $explanations  explanation template by locale
     */
    public function __construct(
        public string $id,
        public string $key,
        public int $priority,
        public string $sellerCountry,
        public string $shipFromCountry,
        public string $shipToCountry,
        public ?string $buyerType,
        public ?string $productGroup,
        public ?bool $requiresOssExceeded,
        public ?bool $requiresMailOrderExceeded,
        public ?bool $requiresValidVies,
        public ?string $maxConsignmentValueEur,
        public ?string $resolvedVatCode,
        public RateResolution $rateResolution,
        public ?string $regime,
        public array $flags = [],
        public array $names = [],
        public array $explanations = [],
    ) {}

    public function name(string $locale): string
    {
        return $this->names[$locale] ?? $this->names['en'] ?? $this->key;
    }

    public function explanation(string $locale): string
    {
        return $this->explanations[$locale] ?? $this->explanations['en'] ?? $this->key;
    }

    public function hasFlag(string $flag): bool
    {
        return in_array($flag, $this->flags, true);
    }
}
