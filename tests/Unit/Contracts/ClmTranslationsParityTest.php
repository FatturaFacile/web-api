<?php

declare(strict_types=1);

use Database\Seeders\Translations\ClmContractsFrontendTranslations;

it('maintains strict 4-locale parity (it, en, de, fr) for all CLM frontend translations', function (): void {
    $definitions = ClmContractsFrontendTranslations::definitions();

    expect($definitions)->not->toBeEmpty();

    $it = ClmContractsFrontendTranslations::all('it');
    $en = ClmContractsFrontendTranslations::all('en');
    $de = ClmContractsFrontendTranslations::all('de');
    $fr = ClmContractsFrontendTranslations::all('fr');

    expect(array_keys($it))->toBe(array_keys($en))
        ->and(array_keys($en))->toBe(array_keys($de))
        ->and(array_keys($de))->toBe(array_keys($fr));

    foreach (['it' => $it, 'en' => $en, 'de' => $de, 'fr' => $fr] as $locale => $dict) {
        foreach ($dict as $key => $value) {
            expect(trim($value))->not->toBe('', "Empty translation for [{$locale}] key [{$key}]");
        }
    }
});

it('maintains strict 4-locale parity for lang/{locale}/contracts.php clm keys', function (): void {
    $base = dirname(__DIR__, 3);
    $en = require $base.'/lang/en/contracts.php';
    $it = require $base.'/lang/it/contracts.php';
    $de = require $base.'/lang/de/contracts.php';
    $fr = require $base.'/lang/fr/contracts.php';

    expect($en)->toHaveKey('clm')
        ->and($it)->toHaveKey('clm')
        ->and($de)->toHaveKey('clm')
        ->and($fr)->toHaveKey('clm');

    expect(array_keys($en['clm']))->toBe(array_keys($it['clm']))
        ->and(array_keys($it['clm']))->toBe(array_keys($de['clm']))
        ->and(array_keys($de['clm']))->toBe(array_keys($fr['clm']));
});
