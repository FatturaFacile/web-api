<?php

declare(strict_types=1);

use Database\Seeders\FrontendTranslationSeeder;
use Database\Seeders\Translations\ObservabilityFrontendTranslations;
use Database\Seeders\Translations\ObservabilityOperationsTranslations;
use Modules\Observability\Alerting\AlertNotifier;
use Modules\Observability\Domain\Enums\AlertMetric;
use Modules\Observability\Domain\Enums\AlertSeverity;
use Modules\Observability\Domain\Enums\IncidentStatus;
use Modules\Observability\Domain\Enums\NotificationChannelType;
use Modules\Observability\Domain\Enums\StatusComponent;

it('defines every operations label in the four locales', function (): void {
    foreach (ObservabilityOperationsTranslations::definitions() as $key => $tuple) {
        expect($tuple)->toHaveCount(4, $key);

        foreach ($tuple as $text) {
            expect($text)->toBeString()->not->toBe('', $key);
        }
    }
});

it('does not overlap the keys of the other observability dictionaries', function (): void {
    $overlap = array_intersect_key(ObservabilityOperationsTranslations::definitions(), ObservabilityFrontendTranslations::definitions());

    expect(array_keys($overlap))->toBe([]);
});

it('serves every code the operations API can report', function (): void {
    $keys = array_keys(ObservabilityOperationsTranslations::all('en'));
    $upper = fn (string $prefix, array $values): array => array_map(fn (string $value): string => $prefix.strtoupper($value), $values);

    $required = [
        ...$upper('OBSERVABILITY.OPS.COMPONENT.', StatusComponent::values()),
        ...$upper('OBSERVABILITY.OPS.SEVERITY.', AlertSeverity::values()),
        ...$upper('OBSERVABILITY.OPS.INCIDENT_STATUS.', array_map(fn (IncidentStatus $status): string => $status->value, IncidentStatus::cases())),
        ...$upper('OBSERVABILITY.OPS.METRIC.', AlertMetric::values()),
        ...$upper('OBSERVABILITY.OPS.CHANNEL.', NotificationChannelType::values()),
        ...$upper('OBSERVABILITY.OPS.SLO.STATUS.', ['meeting', 'at_risk', 'breached', 'no_data']),
        ...$upper('OBSERVABILITY.OPS.STATUS_PAGE.OVERALL.', ['operational', 'degraded', 'outage', 'maintenance']),
        'NAV.OBSERVABILITY_SIGNALS', 'NAV.OBSERVABILITY_EXPLORER', 'NAV.OBSERVABILITY_ALERTING',
        'PAGE_TITLE.OBSERVABILITY_SIGNALS', 'PAGE_TITLE.OBSERVABILITY_EXPLORER', 'PAGE_TITLE.OBSERVABILITY_ALERTING',
    ];

    expect(array_values(array_diff($required, $keys)))->toBe([]);
});

it('registers the labels in the API-served frontend dictionary of each locale', function (): void {
    foreach (['it' => 0, 'en' => 1, 'de' => 2, 'fr' => 3] as $locale => $index) {
        $dictionary = FrontendTranslationSeeder::dictionary($locale);

        foreach (ObservabilityOperationsTranslations::definitions() as $key => $tuple) {
            expect($dictionary[$key] ?? null)->toBe($tuple[$index], "{$locale} {$key}");
        }
    }
});

it('rejects an unsupported locale', function (): void {
    ObservabilityOperationsTranslations::all('es');
})->throws(InvalidArgumentException::class);

it('keeps the backend messages in strict parity across the four locales', function (): void {
    $flatten = function (array $lines, string $prefix = '') use (&$flatten): array {
        $keys = [];

        foreach ($lines as $key => $value) {
            is_array($value) ? array_push($keys, ...$flatten($value, $prefix.$key.'.')) : $keys[] = $prefix.$key;
        }

        return $keys;
    };

    $reference = $flatten(require lang_path('en/observability.php'));
    sort($reference);

    foreach (['it', 'de', 'fr'] as $locale) {
        $keys = $flatten(require lang_path($locale.'/observability.php'));
        sort($keys);

        expect($keys)->toBe($reference, $locale);
    }

    expect($reference)->toContain('alerts.notification_line', 'errors.invalid_webhook', 'messages.created');
});

it('writes the notification in the language of the application', function (): void {
    foreach (['it' => 'ALLARME APERTO', 'en' => 'ALERT OPENED', 'de' => 'ALARM AUSGELÖST', 'fr' => 'ALERTE DÉCLENCHÉE'] as $locale => $expected) {
        app()->setLocale($locale);

        expect(app(AlertNotifier::class)->text(['event' => 'opened', 'severity' => 'critical', 'title' => 'API', 'observed_value' => 12.0, 'threshold' => 5.0]))
            ->toContain($expected)->toContain('CRITICAL');
    }
});
