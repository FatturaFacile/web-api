<?php

declare(strict_types=1);

namespace Modules\Wms\Scanning\Gs1;

/**
 * What a raw scan is, before any record is looked up: the symbology, the kind of code (GS1 element string, EPC, EAN/UPC,
 * SSCC, URL, JSON or a plain internal code), its application identifiers and the attributes read from them.
 *
 * Attributes use fixed keys: gtin, sscc, lot, serial, expiry_date, best_before_date, production_date, packaging_date, count,
 * net_weight_kg, gross_weight_kg..., internal_sku, location.
 */
final readonly class DecodedScan
{
    /**
     * @param  list<array{ai: string, key: string, kind: string, raw: string, value: string, unit: ?string, valid: bool, error: ?string}>  $elements
     * @param  array<string, string>  $attributes
     * @param  array<string, mixed>|null  $epc
     * @param  list<string>  $errors
     * @param  list<string>  $warnings
     */
    public function __construct(
        public string $raw,
        public string $normalized,
        public ?string $symbologyIdentifier,
        public string $symbology,
        public string $kind,
        public bool $isGs1,
        public array $elements,
        public array $attributes,
        public ?array $epc,
        public array $errors,
        public array $warnings,
    ) {}

    public function attribute(string $key): ?string
    {
        return $this->attributes[$key] ?? null;
    }

    /**
     * The expiry the code carries: the use-by date (AI 17), else the best-before date (AI 15).
     */
    public function expiry(): ?string
    {
        return $this->attribute('expiry_date') ?? $this->attribute('best_before_date');
    }

    /**
     * Units the code counts: AI 30 / 37 (variable count). Null when the code does not carry one.
     */
    public function count(): ?string
    {
        return $this->attribute('count');
    }

    public function isValid(): bool
    {
        return $this->errors === [];
    }

    /**
     * @return array<string, mixed>
     */
    public function toArray(): array
    {
        return [
            'raw' => $this->raw,
            'normalized' => $this->normalized,
            'symbology_identifier' => $this->symbologyIdentifier,
            'symbology' => $this->symbology,
            'kind' => $this->kind,
            'is_gs1' => $this->isGs1,
            'valid' => $this->isValid(),
            'elements' => array_map(static fn (array $element): array => $element + ['label' => (string) __(Gs1Catalog::labelKey($element['ai']))], $this->elements),
            'attributes' => $this->attributes === [] ? (object) [] : $this->attributes,
            'epc' => $this->epc,
            'errors' => $this->errors,
            'warnings' => $this->warnings,
        ];
    }
}
