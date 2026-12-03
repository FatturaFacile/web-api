<?php

declare(strict_types=1);

use App\Models\Tenant;
use Database\Seeders\CustomFieldsDictionarySeeder;
use Database\Seeders\CustomFieldsPrintTemplateSeeder;
use Illuminate\Support\Facades\DB;
use Illuminate\Testing\TestResponse;

require_once __DIR__.'/../Treasury/TreasurySupport.php';

const CF_API = '/api/v1/custom-fields';
const CF_CONTACTS = '/api/v1/crm/contacts';

/**
 * Builders of the custom fields and print template tests (Mod 010): a company and a second one, an administrator signed in, the global dictionary and the
 * system print templates. Definitions and records are driven through the API.
 */
function cfSetUp(object $test, string $role = 'admin'): void
{
    $test->tenant = Tenant::create([
        'name' => 'Studio '.strtoupper(substr(md5((string) microtime(true)), 0, 5)),
        'legal_name' => 'Studio Rossi Srl',
        'country' => 'IT',
        'default_currency' => 'EUR',
        'vat_number' => 'IT01234567897',
    ]);
    $test->otherTenant = Tenant::create(['name' => 'Altro Studio', 'legal_name' => 'Altro Studio Sagl', 'country' => 'CH', 'default_currency' => 'CHF']);
    (new CustomFieldsDictionarySeeder)->run();
    (new CustomFieldsPrintTemplateSeeder)->run();
    $test->actor = treasuryActor($test, $role);
}

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function cfDefinitionPayload(array $overrides = []): array
{
    return array_merge([
        'entity_type' => 'customer',
        'key' => 'account_manager',
        'label' => 'Account manager',
        'type' => 'text',
    ], $overrides);
}

/**
 * Creates a definition through the API and answers its data.
 *
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function cfDefine(object $test, array $overrides = []): array
{
    return $test->postJson(CF_API.'/definitions', cfDefinitionPayload($overrides))->assertCreated()->json('data');
}

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function cfContactPayload(array $overrides = []): array
{
    return array_merge(['type' => 'client', 'country' => 'IT', 'legal_type' => 'company', 'company_name' => 'Rossi '.uniqid()], $overrides);
}

/**
 * Creates a customer through the API and answers the response.
 *
 * @param  array<string, mixed>  $overrides
 */
function cfCreateContact(object $test, array $overrides = []): TestResponse
{
    return $test->postJson(CF_CONTACTS, cfContactPayload($overrides));
}

/**
 * The rows of a list answer, whether the list is paginated or not.
 *
 * @return list<array<string, mixed>>
 */
function cfRows(TestResponse $response): array
{
    $data = $response->json('data');

    return array_values(is_array($data) && isset($data['data']) ? $data['data'] : (array) $data);
}

/**
 * A minimal template payload (one text block) for the print template API.
 *
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function cfTemplatePayload(array $overrides = []): array
{
    return array_merge([
        'document_type' => 'invoice',
        'name' => 'Branded invoice '.uniqid(),
        'page_format' => 'A4',
        'orientation' => 'portrait',
        'margins' => ['top' => 12, 'right' => 12, 'bottom' => 12, 'left' => 12],
        'fonts' => ['body' => 'Helvetica', 'heading' => 'Helvetica', 'source' => 'system', 'size' => 10],
        'palette' => ['primary' => '#0f766e', 'secondary' => '#334155', 'accent' => '#f59e0b'],
        'blocks' => [
            ['id' => 'b1', 'type' => 'company_header', 'props' => ['show_logo' => false]],
            ['id' => 'b2', 'type' => 'document_meta', 'props' => ['fields' => ['number', 'date']]],
            ['id' => 'b3', 'type' => 'line_items', 'props' => ['columns' => ['description', 'quantity', 'line_total']]],
            ['id' => 'b4', 'type' => 'totals', 'props' => ['rows' => ['net', 'gross']]],
        ],
    ], $overrides);
}

/**
 * Creates a print template through the API and answers its data.
 *
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function cfCreateTemplate(object $test, array $overrides = []): array
{
    return $test->postJson(CF_API.'/print-templates', cfTemplatePayload($overrides))->assertCreated()->json('data');
}

/** Number of definitions stored for a company, archived ones included. */
function cfDefinitionCount(string $tenantId): int
{
    return DB::table('custom_field_definitions')->where('tenant_id', $tenantId)->count();
}
