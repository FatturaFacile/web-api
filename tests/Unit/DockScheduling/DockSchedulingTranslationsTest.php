<?php

declare(strict_types=1);

use Database\Seeders\Translations\DockSchedulingPublicTranslations;
use Database\Seeders\Translations\DockSchedulingTranslations;
use Database\Seeders\Translations\DockSchedulingUiTranslations;
use Modules\DockScheduling\Domain\Enums\DriverLanguage;

/**
 * @return list<string>
 */
function dockSourceMatches(string $pattern): array
{
    $found = [];

    foreach (new RecursiveIteratorIterator(new RecursiveDirectoryIterator(dirname(__DIR__, 3).'/modules/113_DockScheduling/src', FilesystemIterator::SKIP_DOTS)) as $file) {
        if (str_ends_with($file->getFilename(), '.php')) {
            preg_match_all($pattern, (string) file_get_contents($file->getPathname()), $matches);
            $found = array_merge($found, $matches[1]);
        }
    }

    return array_values(array_unique($found));
}

it('has every backend text in the six languages with the same placeholders', function (): void {
    foreach (DockSchedulingTranslations::backend() as $key => $texts) {
        expect($texts)->toHaveCount(6, $key);

        $placeholders = [];

        foreach ($texts as $text) {
            expect(trim($text))->not->toBe('', $key);
            preg_match_all('/\{[a-z_]+\}/', $text, $found);
            sort($found[0]);
            $placeholders[] = $found[0];
        }

        expect(array_unique(array_map('serialize', $placeholders)))->toHaveCount(1, $key);
    }
});

it('has an error text for every error code the module can raise', function (): void {
    $codes = dockSourceMatches("/DockSchedulingException::refuse\(\s*'([a-z_]+)'/");
    $codes = array_merge($codes, dockSourceMatches("/'(booking_not_confirmed|booking_cancelled|already_checked_in)'/"));

    expect($codes)->not->toBeEmpty();

    foreach (array_unique($codes) as $code) {
        expect(DockSchedulingTranslations::backend())->toHaveKey('DOCK_SCHEDULING.ERR.'.$code);
    }
});

it('has a message text for every success message the controllers send', function (): void {
    $codes = dockSourceMatches("/\\\$this->message\('([A-Z_]+)'/");
    $codes = array_merge($codes, dockSourceMatches("/message\([^,]+,\s*'([A-Z_]+)'/"));

    expect($codes)->not->toBeEmpty();

    foreach (array_unique($codes) as $code) {
        expect(DockSchedulingTranslations::backend())->toHaveKey('DOCK_SCHEDULING.MSG.'.$code);
    }
});

it('has the notification and pass texts the services read', function (): void {
    foreach (['NOTIFY.CALL_TO_DOCK', 'NOTIFY.BOOKING_LINK', 'NOTIFY.BOOKING_LINK_SUBJECT', 'MSG.PASS_INSTRUCTION_1', 'MSG.PASS_INSTRUCTION_2', 'MSG.PASS_INSTRUCTION_3', 'MSG.CHECK_IN_DONE'] as $key) {
        expect(DockSchedulingTranslations::backend())->toHaveKey('DOCK_SCHEDULING.'.$key);
    }
});

it('covers the six languages of the drivers in the public texts of the portal and the kiosk', function (): void {
    expect(array_keys(DockSchedulingTranslations::Languages))->toBe(['it', 'en', 'de', 'fr', 'pl', 'ro'])
        ->and(DriverLanguage::values())->toEqualCanonicalizing(['it', 'de', 'fr', 'en', 'pl', 'ro']);

    $public = DockSchedulingPublicTranslations::definitions();
    expect($public)->not->toBeEmpty();

    foreach ($public as $key => $texts) {
        expect($key)->toMatch('/^DOCK_SCHEDULING\.(PORTAL|KIOSK)\./')->and($texts)->toHaveCount(6, $key);

        foreach ($texts as $index => $text) {
            expect(trim((string) $text))->not->toBe('', $key.' #'.$index);
        }
    }
});

it('keeps the labels of the Angular screens in the four languages of the platform', function (): void {
    foreach (DockSchedulingUiTranslations::definitions() as $key => $texts) {
        expect($texts)->toHaveCount(4, $key);

        foreach ($texts as $text) {
            expect(trim((string) $text))->not->toBe('', $key);
        }
    }

    foreach (['it', 'en', 'de', 'fr'] as $locale) {
        expect(DockSchedulingTranslations::all($locale))->toHaveCount(count(DockSchedulingUiTranslations::definitions()));
    }

    expect(fn () => DockSchedulingTranslations::all('pl'))->toThrow(InvalidArgumentException::class);
});

it('serves every language of the module through forLocale, Polish and Romanian for the public pages and the backend only', function (): void {
    $pl = DockSchedulingTranslations::forLocale('pl');

    expect($pl)->toHaveKey('DOCK_SCHEDULING.ERR.ppe_incomplete')
        ->and(array_filter(array_keys($pl), fn (string $key): bool => str_starts_with($key, 'DOCK_SCHEDULING.UI.')))->toBe([])
        ->and(DockSchedulingTranslations::forLocale('de'))->toHaveKey('DOCK_SCHEDULING.ERR.ppe_incomplete');
});
