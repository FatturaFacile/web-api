<?php

declare(strict_types=1);

use Database\Seeders\FrontendTranslationSeeder;
use Database\Seeders\Translations\ProjectTimesheetsFrontendTranslations;
use Modules\Projects\Models\ProjectExpenseItem;
use Modules\Projects\Services\Timesheets\WeeklyTimesheetService;

/**
 * Every label the API serves as a translation key must exist in each locale of the frontend dictionary.
 *
 * @return list<string>
 */
function timesheetLabelKeys(): array
{
    $keys = ['PROJECT_TIMESHEETS.DISCREPANCY_ALERT'];

    foreach ([...(array) config('project_timesheets.activity_types'), WeeklyTimesheetService::DefaultActivity] as $code) {
        $keys[] = 'PROJECT_TIMESHEETS.ACTIVITY_'.$code;
    }

    foreach (ProjectExpenseItem::Categories as $code) {
        $keys[] = 'PROJECT_TIMESHEETS.CATEGORY_'.$code;
    }

    return $keys;
}

test('the labels served by the API are translated in every locale', function (string $locale): void {
    $dictionary = FrontendTranslationSeeder::dictionary($locale);

    foreach (timesheetLabelKeys() as $key) {
        expect($dictionary)->toHaveKey($key);
        expect(trim($dictionary[$key]))->not->toBe('');
    }
})->with(['it', 'en', 'de', 'fr']);

test('the four languages of the timesheet dictionary carry the same keys and placeholders', function (): void {
    foreach (ProjectTimesheetsFrontendTranslations::definitions() as $key => $texts) {
        expect($texts)->toHaveCount(4);

        $placeholders = array_map(static fn (string $text): array => (static function (string $text): array {
            preg_match_all('/\{(\w+)\}/', $text, $matches);
            sort($matches[1]);

            return $matches[1];
        })($text), $texts);

        expect(array_unique(array_map('json_encode', $placeholders)))->toHaveCount(1, "Placeholders of {$key} differ between languages.");
        expect(str_starts_with($key, 'PROJECT_TIMESHEETS.'))->toBeTrue();
    }
});

test('the backend messages of the weekly timesheet exist in the four languages', function (): void {
    $keys = ['weekly.nothing_to_submit', 'weekly.discrepancy_not_acknowledged', 'weekly.locked', 'timer.none_running', 'expense_report.locked', 'expense_report.fx_rate_missing'];

    foreach (['it', 'en', 'de', 'fr'] as $locale) {
        foreach ($keys as $key) {
            expect(trans("projects_errors.{$key}", [], $locale))->not->toBe("projects_errors.{$key}");
        }
    }
});
