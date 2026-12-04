<?php

declare(strict_types=1);

use App\Models\Tenant;
use Database\Seeders\SystemPrintTemplatesSeeder;
use Modules\PrintDesigner\Domain\Services\SystemTemplateCatalog;
use Modules\PrintDesigner\Models\PrintDocumentTemplate;

require_once __DIR__.'/../Treasury/TreasurySupport.php';

const PD_API = '/api/v1/print-templates';

/**
 * Builders of the print designer tests (Mod 142): an Italian company with a second tenant for isolation checks, a finance user signed in, and the
 * global system templates.
 */
function pdSetUp(object $test, string $role = 'accountant'): void
{
    $test->tenant = Tenant::create(['name' => 'Stampa Srl', 'legal_name' => 'Stampa Srl', 'country' => 'IT', 'default_currency' => 'EUR', 'vat_number' => 'IT01234567897']);
    $test->otherTenant = Tenant::create(['name' => 'Altra Srl', 'legal_name' => 'Altra Srl', 'country' => 'IT', 'default_currency' => 'EUR']);
    (new SystemPrintTemplatesSeeder)->run();
    $test->actor = treasuryActor($test, $role);
}

/**
 * A minimal valid text layout of an invoice.
 *
 * @param  list<array<string, mixed>>  $extraElements
 * @return array<string, mixed>
 */
function pdLayout(array $extraElements = []): array
{
    return ['schema_version' => 1, 'elements' => [
        ['id' => 'title', 'type' => 'text', 'x' => 15, 'y' => 20, 'width' => 100, 'height' => 10, 'content' => 'Invoice {{Document.Number}}'],
        ...$extraElements,
    ]];
}

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function pdPayload(array $overrides = []): array
{
    return array_merge([
        'name' => 'Custom invoice', 'document_type' => 'invoice', 'page_size' => 'a4', 'orientation' => 'portrait',
        'layout_schema_json' => pdLayout(), 'change_summary' => 'first version',
    ], $overrides);
}

/**
 * @param  array<string, mixed>  $overrides
 */
function pdCreate(object $test, array $overrides = []): string
{
    return (string) $test->postJson(PD_API, pdPayload($overrides))->assertCreated()->json('data.id');
}

function pdSystemTemplate(string $key): PrintDocumentTemplate
{
    return PrintDocumentTemplate::withoutGlobalScopes()->where('system_key', $key)->firstOrFail();
}

/**
 * The layout of the Swiss system invoice with one more element, for the compliance checks.
 *
 * @return array<string, mixed>
 */
function pdSwissLayout(): array
{
    return SystemTemplateCatalog::swissInvoice();
}
