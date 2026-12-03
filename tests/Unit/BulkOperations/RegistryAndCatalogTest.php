<?php

declare(strict_types=1);

use Database\Seeders\Translations\BulkOperationsCatalogTranslations;
use Modules\BulkOperations\Domain\Enums\BulkFieldType;
use Modules\BulkOperations\Domain\Enums\BulkOperationStatus;
use Modules\BulkOperations\Domain\Enums\BulkOperationType;
use Modules\BulkOperations\Domain\Enums\BulkUpdateMode;
use Modules\BulkOperations\Domain\Enums\DedupeStrategy;
use Modules\BulkOperations\Domain\Enums\UpdateMode;
use Modules\BulkOperations\Domain\Registry\BulkEntityDefinition;
use Modules\BulkOperations\Domain\Registry\BulkFieldDefinition;
use Modules\BulkOperations\Services\Quality\QualityCatalog;
use Modules\BulkOperations\Services\Registry\BulkEntityRegistry;

test('the registry covers the core business entities and keeps the import-only entities apart', function (): void {
    $registry = new BulkEntityRegistry;

    expect($registry->keys())->toEqualCanonicalizing([
        'customers', 'suppliers', 'products', 'product_categories', 'chart_of_accounts', 'vat_codes', 'payment_terms', 'warehouses', 'employees', 'assets', 'invoices', 'journal_entries',
    ])
        ->and($registry->get('customers')->importable)->toBeTrue()
        ->and($registry->get('invoices')->importable)->toBeFalse()
        ->and($registry->get('invoices')->exportable)->toBeTrue()
        ->and($registry->get('products')->isBulkUpdatable())->toBeTrue()
        ->and($registry->get('invoices')->isBulkUpdatable())->toBeFalse()
        ->and($registry->get('customers')->fixedAttributes)->toBe(['type' => 'customer'])
        ->and($registry->get('suppliers')->fixedAttributes)->toBe(['type' => 'supplier']);
});

test('every entity is consistent: dedupe keys, label and search fields point at declared fields and lookups name their target', function (): void {
    foreach ((new BulkEntityRegistry)->all() as $entity) {
        $names = $entity->fieldNames();
        expect($names)->toBe(array_values(array_unique($names)));

        foreach ($entity->dedupeKeys as $code => $fields) {
            expect(array_diff($fields, $names))->toBe([], "{$entity->key}.{$code}");
            expect($entity->dedupeColumns($code))->toHaveCount(count($fields));
        }

        expect(array_diff($entity->labelFields, $names))->toBe([], $entity->key)
            ->and(array_diff($entity->atLeastOne, $names))->toBe([], $entity->key);

        foreach ($entity->fields as $field) {
            expect($field->type === BulkFieldType::Lookup)->toBe($field->isLookup(), "{$entity->key}.{$field->name}");

            if ($field->isLookup()) {
                expect($field->lookup)->toHaveKeys(['model', 'match', 'target'])
                    ->and($field->column())->toBe($field->lookup['target']);
            }
        }
    }
});

test('every registry entry has a text in the catalog, in all four languages', function (): void {
    $catalog = BulkOperationsCatalogTranslations::definitions();
    $required = [];

    foreach ((new BulkEntityRegistry)->all() as $entity) {
        $required[] = 'BULK.ENTITY.'.$entity->key;

        foreach ($entity->fields as $field) {
            $required[] = 'BULK.FIELD.'.$field->name;
            $required[] = 'BULK.TYPE_FIELD.'.$field->type->value;
        }

        foreach (array_keys($entity->dedupeKeys) as $code) {
            $required[] = 'BULK.DEDUPE.'.$code;
        }

        foreach (QualityCatalog::dedupeRulesFor($entity) as $code) {
            $required[] = 'BULK.RULE.'.$code;
        }

        foreach (QualityCatalog::integrityFor($entity) as $code) {
            $required[] = 'BULK.RULE.'.$code;
            $required[] = 'BULK.ERR.'.$code;
        }
    }

    foreach (array_keys(QualityCatalog::Normalizers) as $code) {
        $required[] = 'BULK.NORM.'.$code;
    }

    foreach (BulkOperationStatus::cases() as $case) {
        $required[] = 'BULK.STATUS.'.$case->value;
    }

    foreach (BulkOperationType::cases() as $case) {
        $required[] = 'BULK.TYPE.'.$case->value;
    }

    foreach (DedupeStrategy::cases() as $case) {
        $required[] = 'BULK.STRATEGY.'.$case->value;
    }

    foreach ([...UpdateMode::cases(), ...BulkUpdateMode::cases()] as $case) {
        $required[] = 'BULK.UPDATEMODE.'.$case->value;
    }

    expect(array_values(array_diff(array_unique($required), array_keys($catalog))))->toBe([]);
});

test('the catalog has the same non-empty keys and placeholders in italian, english, german and french', function (): void {
    $reference = BulkOperationsCatalogTranslations::all('en');

    foreach (['it', 'de', 'fr'] as $locale) {
        $texts = BulkOperationsCatalogTranslations::all($locale);

        expect(array_keys($texts))->toBe(array_keys($reference));

        foreach ($texts as $key => $text) {
            expect(trim($text))->not->toBe('', "{$locale} {$key}");

            preg_match_all('/\{(\w+)\}/', $reference[$key], $expected);
            preg_match_all('/\{(\w+)\}/', $text, $actual);
            expect($actual[1])->toEqualCanonicalizing($expected[1], "{$locale} {$key}");
        }
    }

    expect(fn () => BulkOperationsCatalogTranslations::all('es'))->toThrow(InvalidArgumentException::class);
});

test('an entity definition resolves its lookup columns and rejects unknown keys', function (): void {
    $entity = (new BulkEntityRegistry)->get('products');

    expect($entity->requireField('category_name')->column())->toBe('category_id')
        ->and($entity->requireField('sku')->column())->toBe('sku')
        ->and($entity->toArray()['dedupe_keys'][0])->toBe(['code' => 'sku', 'label_key' => 'BULK.DEDUPE.sku', 'fields' => ['sku']]);

    $entity->requireField('nope');
})->throws(InvalidArgumentException::class);

test('another module can register its own entity', function (): void {
    $registry = new BulkEntityRegistry;
    $registry->register(new BulkEntityDefinition(key: 'demo', model: stdClass::class, fields: [new BulkFieldDefinition('name')]));

    expect($registry->has('demo'))->toBeTrue()
        ->and($registry->get('demo')->fieldNames())->toBe(['name']);

    $registry->get('missing');
})->throws(InvalidArgumentException::class);
