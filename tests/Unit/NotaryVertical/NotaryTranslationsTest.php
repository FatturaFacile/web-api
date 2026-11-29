<?php

declare(strict_types=1);

use Database\Seeders\Translations\NotaryCatalogTranslations;
use Database\Seeders\Translations\NotaryUiFrontendTranslations;
use Modules\NotaryVertical\Domain\Enums\AssetType;
use Modules\NotaryVertical\Domain\Enums\BillingDocumentKind;
use Modules\NotaryVertical\Domain\Enums\ChecklistItemType;
use Modules\NotaryVertical\Domain\Enums\ChecklistStatus;
use Modules\NotaryVertical\Domain\Enums\DeedCategory;
use Modules\NotaryVertical\Domain\Enums\DossierStatus;
use Modules\NotaryVertical\Domain\Enums\DueDiligenceStatus;
use Modules\NotaryVertical\Domain\Enums\EscrowStatus;
use Modules\NotaryVertical\Domain\Enums\Jurisdiction;
use Modules\NotaryVertical\Domain\Enums\LedgerAccount;
use Modules\NotaryVertical\Domain\Enums\LedgerBucket;
use Modules\NotaryVertical\Domain\Enums\LedgerDirection;
use Modules\NotaryVertical\Domain\Enums\LedgerMovementType;
use Modules\NotaryVertical\Domain\Enums\MaritalRegime;
use Modules\NotaryVertical\Domain\Enums\MuiStatus;
use Modules\NotaryVertical\Domain\Enums\PartyRole;
use Modules\NotaryVertical\Domain\Enums\PropertyScenario;
use Modules\NotaryVertical\Domain\Enums\RepertorySeries;
use Modules\NotaryVertical\Domain\Enums\RiskLevel;
use Modules\NotaryVertical\Domain\Enums\SosChannel;

const NT_LOCALES = ['it', 'en', 'de', 'fr'];

test('every enumeration value has a label in the four languages', function (): void {
    $enums = [
        Jurisdiction::class, RepertorySeries::class, PartyRole::class, MaritalRegime::class, AssetType::class, ChecklistItemType::class, ChecklistStatus::class,
        RiskLevel::class, DueDiligenceStatus::class, SosChannel::class, LedgerMovementType::class, LedgerBucket::class, LedgerAccount::class, LedgerDirection::class,
        EscrowStatus::class, PropertyScenario::class, BillingDocumentKind::class, MuiStatus::class, DossierStatus::class, DeedCategory::class,
    ];

    foreach (NT_LOCALES as $locale) {
        $texts = NotaryCatalogTranslations::all($locale);
        $missing = [];

        foreach ($enums as $enum) {
            foreach ($enum::values() as $value) {
                if (trim((string) ($texts['NOTARY.V.'.$value] ?? '')) === '') {
                    $missing[] = $enum.'::'.$value;
                }
            }
        }

        expect($missing)->toBe([], "Enum labels missing in {$locale}");
    }
});

test('the cantons, the instruments, the tax codes and the AML factors have a label in the four languages', function (): void {
    $keys = [];

    foreach ((array) config('notary_vertical.cantons') as $canton) {
        $keys[] = 'NOTARY.V.'.$canton;
    }

    foreach (['assegno_circolare', 'bonifico', 'assegno_bancario', 'contanti'] as $instrument) {
        $keys[] = 'NOTARY.V.'.$instrument;
    }

    foreach (['registration_tax', 'mortgage_tax', 'cadastral_tax', 'stamp_duty', 'mortgage_fee', 'substitute_tax', 'first_home_credit', 'archive_tax', 'land_registry_fee', 'transfer_duty', 'stamp_emolument', 'real_estate_gain_tax'] as $code) {
        $keys[] = 'NOTARY.TAX.'.$code;
    }

    foreach (['pep', 'high_risk_country', 'beneficial_owner_missing', 'cash_above_limit', 'cash_payment', 'complex_structure', 'high_value', 'identity_not_verified'] as $reason) {
        $keys[] = 'NOTARY.AML.'.$reason;
    }

    foreach (NT_LOCALES as $locale) {
        $texts = NotaryCatalogTranslations::all($locale);
        $missing = array_values(array_filter($keys, static fn (string $key): bool => trim((string) ($texts[$key] ?? '')) === ''));

        expect($missing)->toBe([], "Texts missing in {$locale}");
    }
});

test('the API messages and errors exist in the four backend dictionaries with the same keys', function (): void {
    $reference = require dirname(__DIR__, 3).'/lang/en/notary_vertical.php';

    foreach (NT_LOCALES as $locale) {
        $lang = require dirname(__DIR__, 3).'/lang/'.$locale.'/notary_vertical.php';

        foreach (['messages', 'errors', 'billing'] as $group) {
            expect(array_keys($lang[$group]))->toBe(array_keys($reference[$group]), "{$group} keys differ in {$locale}");

            foreach ($lang[$group] as $text) {
                expect(trim($text))->not->toBe('');
            }
        }
    }
});

test('the API texts are served to the clients with {name} placeholders', function (): void {
    foreach (NT_LOCALES as $locale) {
        $texts = NotaryCatalogTranslations::all($locale);

        expect($texts['NOTARY.ERR.invalid_transition'])->toContain('{from}')->toContain('{to}')
            ->and($texts['NOTARY.ERR.invalid_transition'])->not->toContain(':from')
            ->and($texts['NOTARY.ERR.payment_split_mismatch'])->toContain('{split}')->toContain('{amount}')
            ->and($texts)->toHaveKey('NOTARY.MSG.deed_stipulated');
    }
});

test('every error code the domain can raise has a text', function (): void {
    $lang = require dirname(__DIR__, 3).'/lang/en/notary_vertical.php';
    $codes = [];

    foreach (new RecursiveIteratorIterator(new RecursiveDirectoryIterator(dirname(__DIR__, 3).'/modules/93_NotaryVertical/src', FilesystemIterator::SKIP_DOTS)) as $file) {
        if (str_ends_with($file->getFilename(), '.php')) {
            preg_match_all("/NotaryException::because\('([a-z_]+)'/", (string) file_get_contents($file->getPathname()), $matches);
            array_push($codes, ...$matches[1]);
        }
    }

    $missing = array_values(array_diff(array_unique($codes), array_keys($lang['errors'])));

    expect($codes)->not->toBeEmpty()
        ->and($missing)->toBe([]);
});

test('every interface text exists in the four languages with the same placeholders', function (): void {
    $definitions = NotaryUiFrontendTranslations::definitions();

    expect($definitions)->not->toBeEmpty();

    foreach ($definitions as $key => $tuple) {
        expect($tuple)->toHaveCount(4);
        $placeholders = [];

        foreach ($tuple as $text) {
            expect(trim($text), $key)->not->toBe('');
            preg_match_all('/\{([a-zA-Z]+)\}/', $text, $matches);
            sort($matches[1]);
            $placeholders[] = $matches[1];
        }

        expect(array_unique(array_map('json_encode', $placeholders)), $key)->toHaveCount(1);
    }
});

test('the UI keys never overlap with the catalogue keys and every key starts with the right namespace', function (): void {
    $ui = array_keys(NotaryUiFrontendTranslations::all('en'));
    $catalog = array_keys(NotaryCatalogTranslations::all('en'));

    expect(array_intersect($ui, $catalog))->toBe([]);

    foreach ($ui as $key) {
        expect($key)->toMatch('/^(NOTARY\.UI\.|NAV\.NOTARY|PAGE_TITLE\.NOTARY)/');
    }
});

test('the frontend dictionary exposes the navigation of every page', function (): void {
    foreach (NT_LOCALES as $locale) {
        $texts = NotaryUiFrontendTranslations::all($locale);

        foreach (['NAV.NOTARY', 'NAV.NOTARY_DASHBOARD', 'NAV.NOTARY_SIMULATOR', 'NAV.NOTARY_DOSSIERS', 'NAV.NOTARY_REPERTORY', 'NAV.NOTARY_LEDGER', 'PAGE_TITLE.NOTARY_DASHBOARD', 'PAGE_TITLE.NOTARY_SIMULATOR', 'PAGE_TITLE.NOTARY_DOSSIERS', 'PAGE_TITLE.NOTARY_REPERTORY', 'PAGE_TITLE.NOTARY_LEDGER'] as $key) {
            expect($texts)->toHaveKey($key);
        }
    }
});
