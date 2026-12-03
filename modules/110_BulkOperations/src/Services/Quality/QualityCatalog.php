<?php

declare(strict_types=1);

namespace Modules\BulkOperations\Services\Quality;

use Modules\BulkOperations\Domain\Enums\BulkFieldType;
use Modules\BulkOperations\Domain\Registry\BulkEntityDefinition;

/**
 * Catalog of the data quality rules of the engine: the normalizers, the integrity checks and the deduplication keys that apply to an
 * entity, with their default severity. The tenant may switch each rule off or change its severity (see QualityRuleSet).
 */
final class QualityCatalog
{
    public const string Normalization = 'normalization';

    public const string Integrity = 'integrity';

    public const string Deduplication = 'deduplication';

    /**
     * Normalizer code => field types it applies to.
     *
     * @var array<string, list<string>>
     */
    public const array Normalizers = [
        'trim' => ['string', 'email', 'iban', 'vat', 'fiscal_code', 'phone', 'postal_code', 'lookup', 'enum'],
        'collapse_spaces' => ['string'],
        'title_case_names' => ['string'],
        'uppercase_codes' => ['string'],
        'lowercase_email' => ['email'],
        'iban' => ['iban'],
        'vat' => ['vat'],
        'fiscal_code' => ['fiscal_code'],
        'phone' => ['phone'],
        'postal_code' => ['postal_code'],
    ];

    /**
     * Integrity check code => default severity.
     *
     * @var array<string, string>
     */
    public const array IntegrityChecks = [
        'invalid_iban' => 'error',
        'invalid_vat' => 'warning',
        'invalid_fiscal_code' => 'warning',
        'invalid_phone' => 'warning',
        'invalid_postal_code' => 'warning',
        'missing_fiscal_identifier' => 'warning',
        'orphan_reference' => 'error',
        'price_outlier' => 'warning',
        'quantity_outlier' => 'warning',
    ];

    /**
     * @return list<string> normalizer codes that apply to at least one field of the entity
     */
    public static function normalizersFor(BulkEntityDefinition $entity): array
    {
        $types = array_unique(array_map(static fn ($field): string => $field->type->value, $entity->fields));

        return array_values(array_filter(
            array_keys(self::Normalizers),
            static fn (string $code): bool => array_intersect(self::Normalizers[$code], $types) !== [],
        ));
    }

    /**
     * @return list<string> integrity check codes that apply to the entity
     */
    public static function integrityFor(BulkEntityDefinition $entity): array
    {
        $codes = $entity->qualityChecks;

        foreach ($entity->fields as $field) {
            $codes = array_merge($codes, match ($field->type) {
                BulkFieldType::Phone => ['invalid_phone'],
                BulkFieldType::PostalCode => ['invalid_postal_code'],
                BulkFieldType::Lookup => ['orphan_reference'],
                BulkFieldType::Iban => ['invalid_iban'],
                BulkFieldType::Vat => ['invalid_vat'],
                BulkFieldType::FiscalCode => ['invalid_fiscal_code'],
                default => [],
            });
        }

        return array_values(array_unique($codes));
    }

    /**
     * @return list<string> deduplication rule codes (one per dedupe key)
     */
    public static function dedupeRulesFor(BulkEntityDefinition $entity): array
    {
        return array_map(static fn (string $code): string => 'dedupe_'.$code, array_keys($entity->dedupeKeys));
    }
}
