<?php

declare(strict_types=1);

use Database\Seeders\Translations\GeneralLedgerLocalizationFrontendTranslations;

test('general ledger localization strings are defined and non-empty in it, en, de, fr', function (): void {
    $definitions = GeneralLedgerLocalizationFrontendTranslations::definitions();
    expect($definitions)->not->toBeEmpty();

    foreach (['it', 'en', 'de', 'fr'] as $locale) {
        $all = GeneralLedgerLocalizationFrontendTranslations::all($locale);
        expect(array_keys($all))->toBe(array_keys($definitions));

        foreach ($all as $key => $value) {
            expect(trim($value))->not->toBe('', "{$locale}: {$key}");
        }
    }
});

test('interpolation placeholders are identical across locales', function (): void {
    foreach (GeneralLedgerLocalizationFrontendTranslations::definitions() as $key => $row) {
        $placeholders = array_map(static function (string $text): array {
            preg_match_all('/\{[a-z_]+\}/', $text, $matches);
            sort($matches[0]);

            return $matches[0];
        }, $row);

        expect($placeholders[1])->toBe($placeholders[0], $key);
        expect($placeholders[2])->toBe($placeholders[0], $key);
        expect($placeholders[3])->toBe($placeholders[0], $key);
    }
});

test('every Swiss MWST ziffer and Italian LIPE VP line rendered by the settlement view has a label', function (): void {
    $keys = array_keys(GeneralLedgerLocalizationFrontendTranslations::definitions());

    foreach (['200', '220', '221', '225', '230', '235', '289', '299', '303', '313', '343', '383', '399', '400', '405', '410', '415', '420', '479', '500', '510'] as $code) {
        expect($keys)->toContain("GL.VAT_ZIFFER_{$code}");
    }

    foreach (['VP2', 'VP3', 'VP4', 'VP5', 'VP6_due', 'VP6_credit', 'VP7', 'VP8', 'VP9', 'VP10', 'VP11', 'VP12', 'VP13', 'VP14_payable', 'VP14_credit'] as $code) {
        expect($keys)->toContain("GL.VAT_LIPE_{$code}");
    }
});

test('dynamic status, regime, basis, period and exemption reason keys are covered', function (): void {
    $keys = array_keys(GeneralLedgerLocalizationFrontendTranslations::definitions());

    foreach (['GL.VAT_STATUS_DRAFT', 'GL.VAT_STATUS_CLOSED', 'GL.VAT_STATUS_FILED', 'GL.VAT_REGIME_EFFECTIVE', 'GL.VAT_REGIME_NET_TAX_RATE', 'GL.VAT_REGIME_FLAT_TAX_RATE', 'GL.VAT_BASIS_AGREED', 'GL.VAT_BASIS_RECEIVED', 'GL.VAT_PERIOD_MONTHLY', 'GL.VAT_PERIOD_QUARTERLY', 'GL.VAT_PERIOD_SEMIANNUAL', 'GL.RET_TAB_CA3', 'GL.RET_TAB_MODELO303', 'GL.RET_TAB_USTVA', 'GL.RET_HINT_CA3', 'GL.RET_HINT_MODELO303', 'GL.RET_HINT_USTVA'] as $key) {
        expect($keys)->toContain($key);
    }

    foreach (['RESALE', 'GOVERNMENT', 'NONPROFIT', 'MANUFACTURING', 'AGRICULTURAL', 'OTHER'] as $reason) {
        expect($keys)->toContain("GL.US_CERT_REASON_{$reason}");
    }
});
