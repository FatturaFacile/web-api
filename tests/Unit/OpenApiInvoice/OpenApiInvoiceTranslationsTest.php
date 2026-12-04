<?php

declare(strict_types=1);

use Database\Seeders\Translations\OpenApiInvoiceFrontendTranslations;
use Modules\OpenApiInvoice\Domain\Enums\ConnectionStatus;
use Modules\OpenApiInvoice\Domain\Enums\InvoiceState;
use Modules\OpenApiInvoice\Domain\Enums\OpenApiCountry;
use Modules\OpenApiInvoice\Domain\Enums\OpenApiEnvironment;
use Modules\OpenApiInvoice\Domain\Enums\WebhookStatus;

/**
 * @return array<string, mixed>
 */
function oaiLang(string $locale): array
{
    return require dirname(__DIR__, 3).'/lang/'.$locale.'/openapi_invoice.php';
}

/**
 * @param  array<string, mixed>  $values
 * @return list<string>
 */
function oaiFlatKeys(array $values, string $prefix = ''): array
{
    $keys = [];

    foreach ($values as $key => $value) {
        $path = $prefix.$key;
        $keys = array_merge($keys, is_array($value) ? oaiFlatKeys($value, $path.'.') : [$path]);
    }

    sort($keys);

    return $keys;
}

it('has the four languages for every frontend key and no empty text', function (): void {
    $definitions = OpenApiInvoiceFrontendTranslations::definitions();
    expect($definitions)->not->toBeEmpty();

    foreach ($definitions as $key => $tuple) {
        expect($tuple)->toHaveCount(4);

        foreach ($tuple as $text) {
            expect(trim($text))->not->toBe('', $key);
        }
    }
});

it('resolves one locale at a time and refuses an unknown one', function (): void {
    foreach (['it', 'en', 'de', 'fr'] as $locale) {
        expect(OpenApiInvoiceFrontendTranslations::all($locale))->toHaveCount(count(OpenApiInvoiceFrontendTranslations::definitions()));
    }

    expect(OpenApiInvoiceFrontendTranslations::all('en')['openapiInvoice.action.save'])->toBe('Save')
        ->and(OpenApiInvoiceFrontendTranslations::all('de')['openapiInvoice.action.save'])->toBe('Speichern');
    expect(fn () => OpenApiInvoiceFrontendTranslations::all('xx'))->toThrow(InvalidArgumentException::class);
});

it('only uses its own key namespace', function (): void {
    foreach (array_keys(OpenApiInvoiceFrontendTranslations::definitions()) as $key) {
        expect($key)->toMatch('/^(openapiInvoice\.|NAV\.OPENAPI_INVOICE|PAGE_TITLE\.OPENAPI_INVOICE)/');
    }
});

it('keeps the backend dictionaries in step across it, de, fr and en', function (): void {
    $reference = oaiFlatKeys(oaiLang('en'));
    expect($reference)->not->toBeEmpty();

    foreach (['it', 'de', 'fr'] as $locale) {
        expect(oaiFlatKeys(oaiLang($locale)))->toBe($reference, $locale);
    }
});

it('translates every API error code for the client too', function (): void {
    $clientKeys = array_keys(OpenApiInvoiceFrontendTranslations::definitions());

    foreach (array_keys(oaiLang('en')['errors']) as $code) {
        expect($clientKeys)->toContain('openapiInvoice.error.'.$code);
    }
});

it('labels every enum case the screens print', function (): void {
    $keys = array_keys(OpenApiInvoiceFrontendTranslations::definitions());

    foreach (InvoiceState::cases() as $case) {
        expect($keys)->toContain('openapiInvoice.state.'.$case->value);
    }
    foreach (OpenApiCountry::cases() as $case) {
        expect($keys)->toContain('openapiInvoice.country.'.$case->value);
    }
    foreach (OpenApiEnvironment::cases() as $case) {
        expect($keys)->toContain('openapiInvoice.environment.'.$case->value);
    }
    foreach (ConnectionStatus::cases() as $case) {
        expect($keys)->toContain('openapiInvoice.connection.'.$case->value);
    }
    foreach (WebhookStatus::cases() as $case) {
        expect($keys)->toContain('openapiInvoice.webhookStatus.'.$case->value);
    }
});
