<?php

declare(strict_types=1);

use Database\Seeders\FrontendTranslationSeeder;
use Modules\DigitalPreservation\Domain\Enums\DossierStatus;
use Modules\DigitalPreservation\Domain\Enums\PeriodicCheckType;

test('the Swiss GeBüV labels and the labels of its enums are translated in the four locales', function (): void {
    $keys = array_merge(
        array_map(fn (PeriodicCheckType $c): string => 'PRESERVATION.CHECK_TYPE_'.strtoupper($c->value), PeriodicCheckType::cases()),
        array_map(fn (DossierStatus $c): string => 'PRESERVATION.DOSSIER_STATUS_'.strtoupper($c->value), DossierStatus::cases()),
        ['PRESERVATION.GEBUEV_TITLE', 'PRESERVATION.GEBUEV_DOSSIER', 'PRESERVATION.GEBUEV_AUDIT_REPORT', 'PRESERVATION.GEBUEV_MANIFEST', 'PRESERVATION.MERKLE_PROOF'],
    );

    foreach (['en', 'it', 'de', 'fr'] as $locale) {
        $dictionary = FrontendTranslationSeeder::dictionary($locale);

        foreach ($keys as $key) {
            expect(trim($dictionary[$key] ?? ''))->not->toBe('', "{$locale} is missing {$key}");
        }
    }
});
