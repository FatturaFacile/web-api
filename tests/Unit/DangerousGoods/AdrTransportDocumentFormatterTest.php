<?php

declare(strict_types=1);

use Database\Seeders\Translations\AdrReachSdsTranslations;
use Modules\DangerousGoods\Domain\Services\AdrTransportDocumentFormatter;

require_once __DIR__.'/DangerousGoodsUnitSupport.php';

/**
 * The ADR.PRINT.* phrases of a language, as the application layer reads them from the translation store.
 *
 * @return array<string, string>
 */
function dgPhrases(string $language): array
{
    $phrases = [];

    foreach (AdrReachSdsTranslations::all($language) as $key => $text) {
        if (str_starts_with($key, 'ADR.PRINT.')) {
            $phrases[substr($key, strlen('ADR.PRINT.'))] = $text;
        }
    }

    return $phrases;
}

test('the official description follows ADR 5.4.1.1.1 in the four languages', function (): void {
    $formatter = new AdrTransportDocumentFormatter;
    $line = dgLine();

    expect($formatter->description($line, 'it'))->toBe('UN 1263 VERNICI, 3, II, (D/E)')
        ->and($formatter->description($line, 'de'))->toBe('UN 1263 FARBE, 3, II, (D/E)')
        ->and($formatter->description($line, 'fr'))->toBe('UN 1263 PEINTURE, 3, II, (D/E)')
        ->and($formatter->description($line, 'en'))->toBe('UN 1263 PAINT, 3, II, (D/E)');
});

test('the subsidiary labels follow the class in parentheses', function (): void {
    $line = dgLine([
        'unNumber' => '1789', 'hazardClass' => '8', 'labels' => ['6.1'], 'packingGroup' => 'II', 'tunnelCode' => 'E',
        'properShippingNames' => ['en' => 'HYDROCHLORIC ACID', 'it' => 'ACIDO CLORIDRICO'],
    ]);

    expect((new AdrTransportDocumentFormatter)->description($line, 'en'))->toBe('UN 1789 HYDROCHLORIC ACID, 8 (6.1), II, (E)')
        ->and((new AdrTransportDocumentFormatter)->description($line, 'it'))->toBe('UN 1789 ACIDO CLORIDRICO, 8 (6.1), II, (E)');
});

test('the technical name of an N.O.S. entry follows the proper shipping name', function (): void {
    $line = dgLine([
        'unNumber' => '1993', 'properShippingNames' => ['it' => 'LIQUIDO INFIAMMABILE, N.A.S.', 'en' => 'FLAMMABLE LIQUID, N.O.S.'],
        'technicalNames' => ['it' => 'toluene', 'en' => 'toluene'],
    ]);

    expect((new AdrTransportDocumentFormatter)->description($line, 'it'))->toBe('UN 1993 LIQUIDO INFIAMMABILE, N.A.S. (toluene), 3, II, (D/E)')
        ->and((new AdrTransportDocumentFormatter)->description($line, 'en'))->toBe('UN 1993 FLAMMABLE LIQUID, N.O.S. (toluene), 3, II, (D/E)');
});

test('a language without a name falls back to English and a line without packing group or tunnel code leaves them out', function (): void {
    $line = dgLine(['unNumber' => '3480', 'hazardClass' => '9', 'labels' => ['9A'], 'packingGroup' => null, 'tunnelCode' => null, 'properShippingNames' => ['en' => 'LITHIUM ION BATTERIES']]);

    expect((new AdrTransportDocumentFormatter)->description($line, 'fr'))->toBe('UN 3480 LITHIUM ION BATTERIES, 9 (9A)');
});

test('the environmental hazard mention is localised', function (): void {
    $formatter = new AdrTransportDocumentFormatter;
    $line = dgLine(['unNumber' => '3082', 'hazardClass' => '9', 'packingGroup' => 'III', 'tunnelCode' => '-', 'environmentallyHazardous' => true]);

    expect($formatter->description($line, 'it', dgPhrases('it')))->toEndWith(', PERICOLOSO PER L’AMBIENTE')
        ->and($formatter->description($line, 'de', dgPhrases('de')))->toEndWith(', UMWELTGEFÄHRDEND')
        ->and($formatter->description($line, 'fr', dgPhrases('fr')))->toEndWith(', DANGEREUX POUR L’ENVIRONNEMENT')
        ->and($formatter->description($line, 'en', dgPhrases('en')))->toEndWith(', ENVIRONMENTALLY HAZARDOUS')
        ->and($formatter->description($line, 'en'))->not->toContain('ENVIRONMENTALLY');
});

test('the 1.1.3.6 statement carries the total points and the threshold in the four languages', function (): void {
    $formatter = new AdrTransportDocumentFormatter;

    expect($formatter->exemptionStatement(640.0, 1000.0, dgPhrases('it')))->toBe('Trasporto secondo 1.1.3.6 ADR — Totale punti: 640/1000')
        ->and($formatter->exemptionStatement(640.5, 1000.0, dgPhrases('en')))->toBe('Transport according to 1.1.3.6 ADR — Total points: 640.5/1000')
        ->and($formatter->exemptionStatement(5.0, 1000.0, dgPhrases('de')))->toBe('Beförderung gemäß 1.1.3.6 ADR — Gesamtpunkte: 5/1000')
        ->and($formatter->exemptionStatement(5.0, 1000.0, dgPhrases('fr')))->toBe('Transport selon 1.1.3.6 ADR — Total des points: 5/1000');
});

test('the limited quantities statement carries the gross mass', function (): void {
    $formatter = new AdrTransportDocumentFormatter;

    expect($formatter->limitedQuantityStatement(120.0, dgPhrases('it')))->toBe('Quantità limitate (LQ): 120 kg lordi')
        ->and($formatter->limitedQuantityStatement(12.25, dgPhrases('en')))->toBe('Limited quantities (LQ): 12.25 kg gross')
        ->and($formatter->limitedQuantityStatement(12.25, []))->toBe('');
});
