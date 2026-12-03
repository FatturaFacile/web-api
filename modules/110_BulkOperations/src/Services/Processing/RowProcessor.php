<?php

declare(strict_types=1);

namespace Modules\BulkOperations\Services\Processing;

use Modules\BulkOperations\Domain\Enums\BulkFieldType;
use Modules\BulkOperations\Domain\Registry\BulkEntityDefinition;
use Modules\BulkOperations\Domain\Registry\BulkFieldDefinition;
use Modules\BulkOperations\Services\Quality\Checksums;
use Modules\BulkOperations\Services\Quality\FieldNormalizer;
use Modules\BulkOperations\Services\Quality\QualityRuleSet;

/**
 * Turns the cells of one file row into a {@see ProcessedRow}: maps columns to fields, applies the enabled normalizers, parses and validates
 * every value, resolves lookups and runs the integrity checks of the tenant's data quality rules.
 */
final class RowProcessor
{
    /**
     * @var array<string, int> field name => column index of the file
     */
    private array $fieldColumns = [];

    /**
     * @var list<string>
     */
    private array $headers;

    /**
     * @var array<string, true>
     */
    private array $normalizers;

    /**
     * @param  list<string>  $headers
     * @param  array<string, string|null>  $mapping  header => field
     * @param  list<string>  $enabledNormalizers
     */
    public function __construct(
        private readonly BulkEntityDefinition $entity,
        array $headers,
        array $mapping,
        array $enabledNormalizers,
        private readonly QualityRuleSet $rules,
        private readonly FieldNormalizer $normalizer,
        private readonly FieldValueParser $parser,
        private readonly LookupResolver $lookups,
    ) {
        $this->headers = $headers;
        $this->normalizers = array_fill_keys($enabledNormalizers, true);

        foreach ($headers as $index => $header) {
            $field = $mapping[$header] ?? null;

            if ($field !== null && $entity->field($field) !== null && ! isset($this->fieldColumns[$field])) {
                $this->fieldColumns[$field] = $index;
            }
        }
    }

    /**
     * @param  list<string|null>  $cells
     */
    public function process(int $rowNumber, array $cells): ProcessedRow
    {
        $raw = [];

        foreach ($this->headers as $index => $header) {
            $raw[$header] = $cells[$index] ?? null;
        }

        $row = new ProcessedRow($rowNumber, $raw);
        $country = $this->country($cells);
        $texts = [];

        foreach ($this->entity->fields as $field) {
            if (! isset($this->fieldColumns[$field->name])) {
                if ($field->default !== null && ! $field->isLookup()) {
                    $parsed = $this->parser->parse($field, $field->default);
                    $row->defaults[$field->column()] = $parsed['ok'] ? $parsed['value'] : $field->default;
                }

                continue;
            }

            $header = $this->headers[$this->fieldColumns[$field->name]];
            $text = $this->normalizer->normalize($field, $cells[$this->fieldColumns[$field->name]] ?? null, $this->normalizers, $country);
            $texts[$field->name] = $text;
            $row->display[$field->name] = $text;

            $this->processField($row, $field, $header, $text, $country);
        }

        $this->entityChecks($row, $texts);

        return $row;
    }

    /**
     * @param  list<string|null>  $cells
     */
    private function country(array $cells): ?string
    {
        $default = isset($this->entity->fixedAttributes['country']) ? (string) $this->entity->fixedAttributes['country'] : 'IT';

        if (! isset($this->fieldColumns['country'])) {
            return $this->entity->field('country') === null && $this->entity->field('country_iso') === null ? null : $default;
        }

        $value = trim((string) ($cells[$this->fieldColumns['country']] ?? ''));

        return $value === '' ? $default : strtoupper($value);
    }

    private function processField(ProcessedRow $row, BulkFieldDefinition $field, string $header, ?string $text, ?string $country): void
    {
        $column = $field->column();

        if ($text === null) {
            if ($field->required) {
                $this->issue($row, $header, $field->name, 'required', 'error');
            }

            $row->attributes[$column] = null;

            if ($field->default !== null) {
                $parsed = $this->parser->parse($field, $field->default);
                $row->defaults[$column] = $parsed['ok'] ? $parsed['value'] : $field->default;
            }

            return;
        }

        if ($field->isLookup()) {
            $id = $this->lookups->resolve($field, $text);

            if ($id === null) {
                $this->checkIssue($row, $header, $field->name, 'orphan_reference', ['value' => $text]);
                $row->attributes[$column] = null;

                return;
            }

            $row->attributes[$column] = $id;

            return;
        }

        $parsed = $this->parser->parse($field, $text);

        if (! $parsed['ok']) {
            $this->issue($row, $header, $field->name, $parsed['code'], 'error', $parsed['params']);
            $row->attributes[$column] = null;

            return;
        }

        $row->attributes[$column] = $parsed['value'];
        $this->integrity($row, $field, $header, $text, $country);
    }

    private function integrity(ProcessedRow $row, BulkFieldDefinition $field, string $header, string $text, ?string $country): void
    {
        switch ($field->type) {
            case BulkFieldType::Iban:
                if (! Checksums::iban($text)) {
                    $this->checkIssue($row, $header, $field->name, 'invalid_iban');
                }
                break;
            case BulkFieldType::Vat:
                if ($this->vatLooksInvalid($text)) {
                    $this->checkIssue($row, $header, $field->name, 'invalid_vat');
                }
                break;
            case BulkFieldType::FiscalCode:
                if ($this->fiscalCodeLooksInvalid($text)) {
                    $this->checkIssue($row, $header, $field->name, 'invalid_fiscal_code');
                }
                break;
            case BulkFieldType::Phone:
                $digits = strlen((string) preg_replace('/\D+/', '', $text));

                if ($digits < 6 || $digits > 15) {
                    $this->checkIssue($row, $header, $field->name, 'invalid_phone');
                }
                break;
            case BulkFieldType::PostalCode:
                $expected = match (strtoupper((string) $country)) {
                    'IT' => '/^\d{5}$/',
                    'CH', 'LI' => '/^\d{4}$/',
                    default => null,
                };

                if ($expected !== null && preg_match($expected, $text) !== 1) {
                    $this->checkIssue($row, $header, $field->name, 'invalid_postal_code');
                }
                break;
            default:
                break;
        }
    }

    /**
     * @param  array<string, string|null>  $texts
     */
    private function entityChecks(ProcessedRow $row, array $texts): void
    {
        if ($this->entity->atLeastOne !== [] && array_filter($this->entity->atLeastOne, static fn (string $name): bool => ($texts[$name] ?? null) !== null) === []) {
            $this->issue($row, null, null, 'missing_identity', 'error', ['fields' => implode(', ', $this->entity->atLeastOne)]);
        }

        if (in_array('missing_fiscal_identifier', $this->entity->qualityChecks, true)) {
            $identifiers = array_filter(['vat_number', 'fiscal_code', 'uid_number'], static fn (string $name): bool => ($texts[$name] ?? null) !== null);

            if ($identifiers === [] && array_intersect(array_keys($this->fieldColumns), ['vat_number', 'fiscal_code', 'uid_number']) !== []) {
                $this->checkIssue($row, null, null, 'missing_fiscal_identifier');
            }
        }

        $sale = $row->attributes['sale_price'] ?? null;
        $cost = $row->attributes['cost_price'] ?? null;

        if (is_numeric($sale) && is_numeric($cost) && (float) $cost > 0 && (float) $sale < (float) $cost) {
            $this->checkIssue($row, null, 'sale_price', 'price_outlier', ['sale' => $sale, 'cost' => $cost]);
        }

        foreach (['sale_price', 'cost_price'] as $priceField) {
            if (is_numeric($row->attributes[$priceField] ?? null) && (float) $row->attributes[$priceField] > 1_000_000) {
                $this->checkIssue($row, null, $priceField, 'price_outlier', ['sale' => $row->attributes[$priceField], 'cost' => $cost]);
            }
        }

        if (is_numeric($row->attributes['min_stock'] ?? null) && (float) $row->attributes['min_stock'] > 1_000_000) {
            $this->checkIssue($row, null, 'min_stock', 'quantity_outlier', ['value' => $row->attributes['min_stock']]);
        }
    }

    private function vatLooksInvalid(string $text): bool
    {
        $compact = strtoupper((string) preg_replace('/[\s\-.]+/', '', $text));

        if (preg_match('/^(?:IT)?(\d{11})$/', $compact, $match) === 1 && ! str_starts_with($compact, 'CHE')) {
            return ! Checksums::italianVat($match[1]);
        }

        if (preg_match('/^CHE(\d{9})(?:MWST|TVA|IVA)?$/', $compact, $match) === 1) {
            return ! Checksums::swissUid($match[1]);
        }

        // Other countries (DE, FR, ...) carry formats the engine does not check
        return str_starts_with($compact, 'IT') || str_starts_with($compact, 'CHE');
    }

    private function fiscalCodeLooksInvalid(string $text): bool
    {
        $code = strtoupper((string) preg_replace('/\s+/', '', $text));

        if (strlen($code) === 11) {
            return ! Checksums::italianVat($code);
        }

        return ! Checksums::italianFiscalCode($code);
    }

    /**
     * An integrity check: skipped when the tenant switched the rule off, severity from the tenant configuration.
     *
     * @param  array<string, scalar|null>  $params
     */
    private function checkIssue(ProcessedRow $row, ?string $header, ?string $field, string $code, array $params = []): void
    {
        if (! $this->rules->isEnabled('integrity', $code)) {
            return;
        }

        $severity = $this->rules->severity($code);

        if ($severity === 'info') {
            return;
        }

        $this->issue($row, $header, $field, $code, $severity, $params);
    }

    /**
     * @param  array<string, scalar|null>  $params
     */
    private function issue(ProcessedRow $row, ?string $header, ?string $field, string $code, string $severity, array $params = []): void
    {
        $row->issues[] = ['column' => $header, 'field' => $field, 'code' => $code, 'severity' => $severity, 'params' => $params];
    }
}
