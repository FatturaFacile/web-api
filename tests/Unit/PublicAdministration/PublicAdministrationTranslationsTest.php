<?php

declare(strict_types=1);

use Database\Seeders\FrontendTranslationSeeder;
use Database\Seeders\Translations\PublicAdministrationTranslations;
use Modules\PublicAdministration\Domain\Enums\CigExemptionReason;
use Modules\PublicAdministration\Domain\Enums\IpaLookupStatus;
use Modules\PublicAdministration\Domain\Enums\NsoCycle;
use Modules\PublicAdministration\Domain\Enums\NsoDocumentKind;
use Modules\PublicAdministration\Domain\Enums\NsoMatchStatus;
use Modules\PublicAdministration\Domain\Enums\NsoOrderStatus;
use Modules\PublicAdministration\Domain\Enums\NsoResponseAction;
use Modules\PublicAdministration\Domain\Enums\PaReferenceBlock;
use Modules\PublicAdministration\Domain\Services\SplitPaymentPolicy;

const PA_TRANSLATION_LOCALES = ['it', 'en', 'de', 'fr'];

/**
 * The PHP source of a folder of the module, as one text (to find the codes the code raises without listing them twice).
 */
function paModuleSource(string $folder): string
{
    $root = dirname(__DIR__, 3).'/modules/100_PublicAdministration/src/'.$folder;
    $source = '';

    foreach (new RecursiveIteratorIterator(new RecursiveDirectoryIterator($root, FilesystemIterator::SKIP_DOTS)) as $file) {
        if ($file->isFile() && $file->getExtension() === 'php') {
            $source .= (string) file_get_contents($file->getPathname())."\n";
        }
    }

    return $source;
}

/**
 * @return list<string> the first capture group of every match of the pattern, without duplicates
 */
function paSourceCodes(string $pattern, string $source): array
{
    preg_match_all($pattern, $source, $matches);

    return array_values(array_unique($matches[1]));
}

function paHasText(string $key): bool
{
    foreach (PA_TRANSLATION_LOCALES as $locale) {
        if (! array_key_exists($key, PublicAdministrationTranslations::all($locale))) {
            return false;
        }
    }

    return true;
}

it('has the same keys in the four locales', function (): void {
    $reference = array_keys(PublicAdministrationTranslations::all('it'));
    sort($reference);

    expect($reference)->not->toBeEmpty();

    foreach (['en', 'de', 'fr'] as $locale) {
        $keys = array_keys(PublicAdministrationTranslations::all($locale));
        sort($keys);

        expect($keys)->toBe($reference);
    }
});

it('has a text for every key in every locale', function (): void {
    foreach (PA_TRANSLATION_LOCALES as $locale) {
        foreach (PublicAdministrationTranslations::all($locale) as $key => $value) {
            expect(trim($value))->not->toBe('', "The text of [{$key}] is empty in [{$locale}].");
        }
    }
});

it('writes the same placeholders in the four locales of a text', function (): void {
    $placeholders = static function (string $text): array {
        preg_match_all('/\{(\w+)\}/', $text, $matches);
        $names = array_unique($matches[1]);
        sort($names);

        return array_values($names);
    };

    $italian = PublicAdministrationTranslations::all('it');

    foreach (['en', 'de', 'fr'] as $locale) {
        foreach (PublicAdministrationTranslations::all($locale) as $key => $value) {
            expect($placeholders($value))->toBe($placeholders($italian[$key]), "The placeholders of [{$key}] differ in [{$locale}].");
        }
    }
});

it('keeps every key in the namespaces of the feature', function (): void {
    foreach (array_keys(PublicAdministrationTranslations::all('en')) as $key) {
        expect($key)->toMatch('/^(PA\.|NAV\.PA_|PAGE_TITLE\.PA_)/');
    }
});

it('refuses a locale it does not carry', function (): void {
    PublicAdministrationTranslations::all('es');
})->throws(InvalidArgumentException::class);

it('has the text of every blocking rule the invoice checks can raise', function (): void {
    $source = paModuleSource('Application').paModuleSource('Domain');
    $codes = paSourceCodes("/new PaIssue\\('([a-z_]+)'/", $source);

    expect($codes)->toContain('cig_missing')->toContain('cup_missing')->toContain('ipa_not_found')->toContain('xsd_violation')->toContain('split_payment_required');

    foreach ($codes as $code) {
        expect(paHasText('PA.ERR.'.$code))->toBeTrue("PA.ERR.{$code} is not translated.");
    }
});

it('has the text of every code the validation rules can reject', function (): void {
    foreach (['cig', 'cup', 'ipa', 'nso_endpoint'] as $kind) {
        expect(paHasText('PA.ERR.'.$kind.'_invalid'))->toBeTrue("PA.ERR.{$kind}_invalid is not translated.");
    }

    expect(paHasText('PA.ERR.recipient_code_invalid'))->toBeTrue();
});

it('has the text of every NSO error the module throws', function (): void {
    $codes = paSourceCodes("/new NsoOrderException\\('([a-z_]+)'/", paModuleSource('Application').paModuleSource('Domain'));

    expect(count($codes))->toBeGreaterThanOrEqual(15);

    foreach ($codes as $code) {
        expect(paHasText('PA.NSO.ERR.'.$code))->toBeTrue("PA.NSO.ERR.{$code} is not translated.");
    }
});

it('has the text of every message the controllers answer with', function (): void {
    $keys = [...paSourceCodes("/message\\('([a-z_]+)'\\)/", paModuleSource('Http')), 'invoice_valid', 'invoice_blocked'];

    expect(count($keys))->toBeGreaterThanOrEqual(8);

    foreach (array_unique($keys) as $key) {
        expect(paHasText('PA.MSG.'.$key))->toBeTrue("PA.MSG.{$key} is not translated.");
    }
});

it('has a label for every case of the enumerations', function (): void {
    $catalogs = [
        'PA.CIG_EXEMPTION' => CigExemptionReason::values(),
        'PA.REFERENCE_BLOCK' => PaReferenceBlock::values(),
        'PA.NSO.STATUS' => NsoOrderStatus::values(),
        'PA.NSO.CYCLE' => NsoCycle::values(),
        'PA.NSO.MATCH' => NsoMatchStatus::values(),
        'PA.NSO.ACTION' => NsoResponseAction::values(),
        'PA.NSO.KIND' => NsoDocumentKind::values(),
        'PA.IPA.STATUS' => IpaLookupStatus::values(),
    ];

    foreach ($catalogs as $prefix => $values) {
        expect($values)->not->toBeEmpty();

        foreach ($values as $value) {
            expect(paHasText($prefix.'.'.$value))->toBeTrue("{$prefix}.{$value} is not translated.");
        }
    }
});

it('has a label for every reason the split payment can be excluded', function (): void {
    $reasons = array_values(array_filter(
        (new ReflectionClass(SplitPaymentPolicy::class))->getConstants(),
        static fn (mixed $value): bool => is_string($value),
    ));

    expect($reasons)->toHaveCount(5);

    foreach ($reasons as $reason) {
        expect(paHasText('PA.SPLIT.REASON.'.$reason))->toBeTrue("PA.SPLIT.REASON.{$reason} is not translated.");
    }
});

it('has a label for every event of the history of an NSO order', function (): void {
    $events = paSourceCodes("/events->record\\(\\\$\\w+, '([a-z_]+)'/", paModuleSource('Application'));

    expect(count($events))->toBeGreaterThanOrEqual(10);

    foreach ($events as $event) {
        expect(paHasText('PA.NSO.EVENT.'.$event))->toBeTrue("PA.NSO.EVENT.{$event} is not translated.");
    }
});

it('serves the Italian and English wording of the rules users meet most', function (): void {
    $italian = PublicAdministrationTranslations::all('it');
    $english = PublicAdministrationTranslations::all('en');

    expect($italian['PA.ERR.cig_missing'])->toContain('CIG')
        ->and($english['PA.ERR.cig_missing'])->toContain('CIG')
        ->and($english['PA.ERR.split_payment_required'])->toContain('Split payment')
        ->and($italian['PA.ERR.split_payment_required'])->toContain('scissione');
});

it('is part of the dictionary the frontend loads from the API', function (): void {
    foreach (PA_TRANSLATION_LOCALES as $locale) {
        $dictionary = FrontendTranslationSeeder::dictionary($locale);

        expect($dictionary)->toHaveKey('PA.ERR.cig_missing')->toHaveKey('PA.NSO.STATUS.accepted');
    }
});
