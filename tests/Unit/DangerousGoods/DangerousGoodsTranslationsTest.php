<?php

declare(strict_types=1);

use Database\Seeders\Data\AdrUnCatalogData;
use Database\Seeders\Translations\AdrHazardPhraseData;
use Database\Seeders\Translations\AdrReachSdsTranslations;
use Modules\DangerousGoods\Domain\Enums\DeliveryStatus;
use Modules\DangerousGoods\Domain\Enums\DispatchChannel;
use Modules\DangerousGoods\Domain\Enums\MixedLoadingRule;
use Modules\DangerousGoods\Domain\Enums\SdsStatus;
use Modules\DangerousGoods\Domain\Enums\SdsTrigger;
use Modules\DangerousGoods\Domain\Enums\SignalWord;

const DG_LOCALES = ['it', 'en', 'de', 'fr'];

test('every text exists in the four languages and is never empty', function (): void {
    $definitions = AdrReachSdsTranslations::definitions();

    expect($definitions)->not->toBeEmpty();

    foreach ($definitions as $tuple) {
        expect($tuple)->toHaveCount(4);

        foreach ($tuple as $text) {
            expect(trim($text))->not->toBe('');
        }
    }
});

test('all() resolves the four locales with the same keys and rejects an unknown locale', function (): void {
    $keys = array_keys(AdrReachSdsTranslations::all('it'));

    foreach (DG_LOCALES as $locale) {
        expect(array_keys(AdrReachSdsTranslations::all($locale)))->toBe($keys);
    }

    expect(fn () => AdrReachSdsTranslations::all('es'))->toThrow(InvalidArgumentException::class);
});

test('the placeholders of a text are the same in the four languages', function (): void {
    foreach (AdrReachSdsTranslations::definitions() as $tuple) {
        $placeholders = array_map(static function (string $text): array {
            preg_match_all('/\{(\w+)\}/', $text, $matches);
            sort($matches[1]);

            return $matches[1];
        }, $tuple);

        expect($placeholders[1])->toBe($placeholders[0])->and($placeholders[2])->toBe($placeholders[0])->and($placeholders[3])->toBe($placeholders[0]);
    }
});

test('every enumeration value has a label in the four languages', function (): void {
    $enums = [
        'TRIGGER' => SdsTrigger::class, 'DELIVERY_STATUS' => DeliveryStatus::class, 'CHANNEL' => DispatchChannel::class, 'SDS_STATUS' => SdsStatus::class,
        'SIGNAL_WORD' => SignalWord::class, 'RULE' => MixedLoadingRule::class,
    ];

    foreach (DG_LOCALES as $locale) {
        $texts = AdrReachSdsTranslations::all($locale);

        foreach ($enums as $group => $enum) {
            foreach ($enum::values() as $value) {
                expect($texts)->toHaveKey('ADR.V.'.$group.'.'.$value);
            }
        }

        foreach (DG_LOCALES as $language) {
            expect($texts)->toHaveKey('ADR.V.LANGUAGE.'.$language);
        }
    }
});

test('every reason code of the seeded mixed loading rules has a text', function (): void {
    $texts = AdrReachSdsTranslations::all('en');

    foreach (AdrUnCatalogData::mixedLoadingRules() as $rule) {
        expect($texts)->toHaveKey('ADR.REASON.'.$rule['reason_code']);
    }
});

test('every error, message and warning code used by the module has a text', function (): void {
    $source = '';
    $iterator = new RecursiveIteratorIterator(new RecursiveDirectoryIterator(dirname(__DIR__, 3).'/modules/98_DangerousGoods/src', FilesystemIterator::SKIP_DOTS));

    foreach ($iterator as $file) {
        if (str_ends_with($file->getFilename(), '.php')) {
            $source .= (string) file_get_contents($file->getPathname());
        }
    }

    $texts = AdrReachSdsTranslations::all('en');

    preg_match_all("/because\('([A-Z_]+)'/", $source, $errors);
    preg_match_all("/this->message\('([a-z_]+)'\)/", $source, $messages);
    preg_match_all("/'code' => '([A-Z_]+)'/", $source, $warnings);
    preg_match_all("/'(ORANGE_PLATES|ADR_EQUIPMENT_KIT|WRITTEN_INSTRUCTIONS|DRIVER_CFP_ADR)'/", $source, $requirements);

    foreach (array_unique($errors[1]) as $code) {
        expect($texts)->toHaveKey('ADR.ERR.'.$code);
    }

    foreach (array_unique($messages[1]) as $code) {
        expect($texts)->toHaveKey('ADR.MSG.'.$code);
    }

    foreach (array_unique($warnings[1]) as $code) {
        expect($texts)->toHaveKey('ADR.WARN.'.$code);
    }

    foreach (array_unique($requirements[1]) as $code) {
        expect($texts)->toHaveKey('ADR.REQ.'.$code);
    }
});

test('the official print and instruction phrases are defined', function (): void {
    $texts = AdrReachSdsTranslations::all('de');

    foreach (['ENVIRONMENTALLY_HAZARDOUS', 'EXEMPTION_1136', 'LIMITED_QUANTITIES', 'SECTION_TITLE', 'TOTAL_POINTS', 'TUNNEL_CODE'] as $phrase) {
        expect($texts)->toHaveKey('ADR.PRINT.'.$phrase);
    }

    foreach (range(1, 11) as $action) {
        expect($texts)->toHaveKey('ADR.INSTR.ACTION_'.$action);
    }

    foreach (range(1, 9) as $class) {
        expect($texts)->toHaveKey('ADR.INSTR.CLASS_'.$class);
    }

    foreach (range(1, 8) as $item) {
        expect($texts)->toHaveKey('ADR.INSTR.EQUIPMENT_'.$item);
    }
});

test('the nine GHS pictograms and the common H and P statements are described', function (): void {
    expect(AdrHazardPhraseData::pictograms())->toHaveCount(9)->and(array_keys(AdrHazardPhraseData::pictograms()))->toBe(['GHS01', 'GHS02', 'GHS03', 'GHS04', 'GHS05', 'GHS06', 'GHS07', 'GHS08', 'GHS09']);

    $texts = AdrReachSdsTranslations::all('it');

    foreach (['H225', 'H319', 'H336', 'H314', 'H410', 'EUH066'] as $code) {
        expect($texts)->toHaveKey('ADR.H.'.$code);
    }

    foreach (['P210', 'P280', 'P303+P361+P353', 'P305+P351+P338', 'P501'] as $code) {
        expect($texts)->toHaveKey('ADR.P.'.$code);
    }

    expect($texts['ADR.H.H225'])->toBe('Liquido e vapori facilmente infiammabili.');
});

test('the seeded catalogue entries are consistent with the transport categories and the packing groups', function (): void {
    $keys = [];

    foreach (AdrUnCatalogData::entries() as $entry) {
        expect($entry['un_number'])->toMatch('/^\d{4}$/')
            ->and($entry['transport_category'])->toBeBetween(0, 4)
            ->and($entry['labels'])->not->toBeEmpty()
            ->and($entry['proper_shipping_name_it'])->not->toBe('')
            ->and($entry['proper_shipping_name_de'])->not->toBe('')
            ->and($entry['proper_shipping_name_fr'])->not->toBe('')
            ->and($entry['proper_shipping_name_en'])->not->toBe('')
            ->and($entry['tunnel_restriction_code'])->toMatch('/^\((B|C|D|E|-)(\/(C|D|E))?\)$/');

        $keys[] = $entry['catalog_key'];
    }

    expect(array_unique($keys))->toHaveCount(count($keys))
        ->and($keys)->toContain('1263-II', '3480-X', '1830-II', '1824-II', '1066-X', '1965-X', '1170-II', '1090-II', '1202-III', '1203-II', '3481-X');
});
