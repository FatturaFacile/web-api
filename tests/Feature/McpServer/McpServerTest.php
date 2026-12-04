<?php

declare(strict_types=1);

use App\Models\Contact;
use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Str;
use Modules\Invoicing\Models\SalesInvoice;
use Modules\McpServer\Models\McpConnection;
use Modules\McpServer\Models\McpToolCall;
use Modules\McpServer\Services\McpConnectionService;

require_once __DIR__.'/../Compliance/ComplianceHelpers.php';

uses(RefreshDatabase::class);

/**
 * @param  list<string>  $scopes
 * @param  list<string>|null  $tools
 * @return array{connection: McpConnection, token: string}
 */
function mcpConnectionFor(Tenant $tenant, array $scopes = ['read'], ?array $tools = null): array
{
    return app(TenantContext::class)->runWithTenant(
        $tenant,
        fn (): array => app(McpConnectionService::class)->create($tenant->id, 'Test client', 'custom', $scopes, $tools, null, null),
    );
}

/**
 * @param  array<string, mixed>  $message
 */
function mcpCall(string $token, array $message): Illuminate\Testing\TestResponse
{
    return test()->postJson('/api/mcp', ['jsonrpc' => '2.0', 'id' => 1, ...$message], ['Authorization' => 'Bearer '.$token]);
}

/**
 * @param  array<string, mixed>  $arguments
 */
function mcpTool(string $token, string $name, array $arguments = []): Illuminate\Testing\TestResponse
{
    return mcpCall($token, ['method' => 'tools/call', 'params' => ['name' => $name, 'arguments' => $arguments]]);
}

beforeEach(function (): void {
    $this->tenant = complianceTenant();
    $this->other = complianceTenant('Beta');
});

test('the endpoint rejects a missing, malformed or revoked token with a JSON-RPC error', function (): void {
    $this->postJson('/api/mcp', ['jsonrpc' => '2.0', 'id' => 1, 'method' => 'ping'])->assertUnauthorized()->assertJsonPath('error.code', -32001);
    mcpCall('mcp_'.str_repeat('x', 48), ['method' => 'ping'])->assertUnauthorized();

    ['connection' => $connection, 'token' => $token] = mcpConnectionFor($this->tenant);
    mcpCall($token, ['method' => 'ping'])->assertOk()->assertJsonPath('result', []);

    $connection->forceFill(['revoked_at' => now()])->save();
    mcpCall($token, ['method' => 'ping'])->assertUnauthorized();
});

test('an expired connection is refused', function (): void {
    ['connection' => $connection, 'token' => $token] = mcpConnectionFor($this->tenant);
    $connection->forceFill(['expires_at' => now()->subMinute()])->save();

    mcpCall($token, ['method' => 'ping'])->assertUnauthorized();
});

test('initialize negotiates the protocol version and records the client', function (): void {
    ['connection' => $connection, 'token' => $token] = mcpConnectionFor($this->tenant);

    mcpCall($token, ['method' => 'initialize', 'params' => ['protocolVersion' => '2025-03-26', 'capabilities' => [], 'clientInfo' => ['name' => 'claude-code', 'version' => '2.0']]])
        ->assertOk()
        ->assertJsonPath('result.protocolVersion', '2025-03-26')
        ->assertJsonPath('result.serverInfo.name', 'fattura-facile')
        ->assertJsonStructure(['result' => ['capabilities' => ['tools', 'resources']]]);

    $fresh = McpConnection::withoutGlobalScopes()->find($connection->id);
    expect($fresh->last_connected_at)->not->toBeNull()
        ->and($fresh->client_info['name'])->toBe('claude-code')
        ->and($fresh->protocol_version)->toBe('2025-03-26');
});

test('notifications get 202 without a body, GET is not supported, and malformed bodies are parse errors', function (): void {
    ['token' => $token] = mcpConnectionFor($this->tenant);

    $this->postJson('/api/mcp', ['jsonrpc' => '2.0', 'method' => 'notifications/initialized'], ['Authorization' => 'Bearer '.$token])->assertStatus(202);
    $this->getJson('/api/mcp', ['Authorization' => 'Bearer '.$token])->assertStatus(405)->assertHeader('Allow', 'POST');
    $this->call('POST', '/api/mcp', [], [], [], ['HTTP_AUTHORIZATION' => 'Bearer '.$token, 'CONTENT_TYPE' => 'application/json'], '{not json')
        ->assertStatus(400)->assertJsonPath('error.code', -32700);
});

test('batches are answered in one array and unknown methods are method-not-found errors', function (): void {
    ['token' => $token] = mcpConnectionFor($this->tenant);

    $response = $this->postJson('/api/mcp', [
        ['jsonrpc' => '2.0', 'id' => 1, 'method' => 'ping'],
        ['jsonrpc' => '2.0', 'id' => 2, 'method' => 'nope/nothing'],
        ['jsonrpc' => '2.0', 'method' => 'notifications/initialized'],
    ], ['Authorization' => 'Bearer '.$token])->assertOk();

    expect($response->json())->toHaveCount(2)
        ->and($response->json('1.error.code'))->toBe(-32601);
});

test('tools/list shows only the tools the connection may use, with JSON schemas', function (): void {
    ['token' => $readOnly] = mcpConnectionFor($this->tenant);
    $names = collect(mcpCall($readOnly, ['method' => 'tools/list'])->assertOk()->json('result.tools'))->pluck('name');

    expect($names)->toContain('search_invoices', 'get_invoice_details', 'list_upcoming_f24_deadlines', 'get_cashflow_summary', 'search_clients_suppliers')
        ->not->toContain('create_draft_invoice', 'create_proforma');

    ['token' => $writer] = mcpConnectionFor($this->tenant, ['read', 'write']);
    $tools = collect(mcpCall($writer, ['method' => 'tools/list'])->json('result.tools'));

    expect($tools->pluck('name'))->toContain('create_draft_invoice', 'create_proforma')
        ->and($tools->firstWhere('name', 'create_draft_invoice')['inputSchema']['required'])->toBe(['client_id', 'lines'])
        ->and($tools->firstWhere('name', 'create_draft_invoice')['annotations']['readOnlyHint'])->toBeFalse();

    ['token' => $restricted] = mcpConnectionFor($this->tenant, ['read'], ['search_invoices']);
    expect(collect(mcpCall($restricted, ['method' => 'tools/list'])->json('result.tools'))->pluck('name')->all())->toBe(['search_invoices']);
});

test('calling a tool outside the allowed list or without the write scope is denied and audited', function (): void {
    ['token' => $token, 'connection' => $connection] = mcpConnectionFor($this->tenant, ['read'], ['search_invoices', 'create_draft_invoice']);

    mcpTool($token, 'get_cashflow_summary')->assertOk()->assertJsonPath('error.code', -32001);
    mcpTool($token, 'create_draft_invoice', ['client_id' => (string) Str::uuid(), 'lines' => [['description' => 'x', 'quantity' => 1, 'unit_price' => 1, 'tax_rate' => 22]]])
        ->assertJsonPath('error.code', -32001);
    mcpTool($token, 'does_not_exist')->assertJsonPath('error.code', -32602);

    $calls = McpToolCall::withoutGlobalScopes()->where('mcp_connection_id', $connection->id)->get();
    expect($calls->where('status', 'denied'))->toHaveCount(2)
        ->and($calls->where('status', 'error'))->toHaveCount(1);
});

test('search_invoices is limited to the tenant of the token and filters by status, amount and number', function (): void {
    $client = Contact::factory()->create(['tenant_id' => $this->tenant->id]);
    $foreign = Contact::factory()->create(['tenant_id' => $this->other->id]);
    SalesInvoice::factory()->create(['tenant_id' => $this->tenant->id, 'contact_id' => $client->id, 'invoice_number' => 'FT-100', 'status' => 'posted', 'total_gross' => '500.00']);
    SalesInvoice::factory()->create(['tenant_id' => $this->tenant->id, 'contact_id' => $client->id, 'invoice_number' => 'FT-200', 'status' => 'draft', 'total_gross' => '9000.00']);
    SalesInvoice::factory()->create(['tenant_id' => $this->other->id, 'contact_id' => $foreign->id, 'invoice_number' => 'FT-SECRET', 'status' => 'posted', 'total_gross' => '700.00']);

    ['token' => $token] = mcpConnectionFor($this->tenant);

    $all = mcpTool($token, 'search_invoices')->assertOk()->json('result.structuredContent');
    expect($all['total'])->toBe(2)->and(collect($all['invoices'])->pluck('number')->all())->not->toContain('FT-SECRET');

    $posted = mcpTool($token, 'search_invoices', ['status' => 'posted'])->json('result.structuredContent');
    expect(collect($posted['invoices'])->pluck('number')->all())->toBe(['FT-100']);

    $big = mcpTool($token, 'search_invoices', ['min_amount' => 1000])->json('result.structuredContent');
    expect(collect($big['invoices'])->pluck('number')->all())->toBe(['FT-200']);

    $byNumber = mcpTool($token, 'search_invoices', ['query' => 'ft-1'])->json('result.structuredContent');
    expect($byNumber['total'])->toBe(1);
});

test('invalid tool arguments come back as a tool error naming the problem', function (): void {
    ['token' => $token] = mcpConnectionFor($this->tenant);

    $result = mcpTool($token, 'search_invoices', ['status' => 'bogus', 'limit' => 9999, 'unknown' => 1])->assertOk()->json('result');

    expect($result['isError'])->toBeTrue()
        ->and($result['content'][0]['text'])->toContain('arguments.status must be one of', 'arguments.limit must be at most', 'arguments.unknown is not allowed');
});

test('get_invoice_details returns lines and refuses an invoice of another tenant', function (): void {
    $client = Contact::factory()->create(['tenant_id' => $this->tenant->id]);
    $mine = SalesInvoice::factory()->create(['tenant_id' => $this->tenant->id, 'contact_id' => $client->id]);
    $foreign = SalesInvoice::factory()->create(['tenant_id' => $this->other->id, 'contact_id' => Contact::factory()->create(['tenant_id' => $this->other->id])->id]);

    ['token' => $token] = mcpConnectionFor($this->tenant);

    $ok = mcpTool($token, 'get_invoice_details', ['invoice_id' => $mine->id])->json('result');
    expect($ok['isError'])->toBeFalse()->and($ok['structuredContent']['id'])->toBe($mine->id)->and($ok['structuredContent'])->toHaveKeys(['lines', 'installments', 'sdi', 'totals']);

    $missing = mcpTool($token, 'get_invoice_details', ['invoice_id' => $foreign->id])->json('result');
    expect($missing['isError'])->toBeTrue()->and($missing['content'][0]['text'])->toBe('Invoice not found.');
});

test('create_draft_invoice and create_proforma only create documents that are never sent to SDI', function (): void {
    $client = Contact::factory()->create(['tenant_id' => $this->tenant->id]);
    ['token' => $token] = mcpConnectionFor($this->tenant, ['read', 'write']);
    $lines = [['description' => 'Consulting', 'quantity' => 2, 'unit_price' => 100, 'tax_rate' => 22]];

    $draft = mcpTool($token, 'create_draft_invoice', ['client_id' => $client->id, 'lines' => $lines])->assertOk()->json('result');
    expect($draft['isError'])->toBeFalse()
        ->and($draft['structuredContent']['status'])->toBe('draft')
        ->and($draft['structuredContent']['sent_to_sdi'])->toBeFalse()
        ->and($draft['structuredContent']['total_gross'])->toBe('244.00');

    $proforma = mcpTool($token, 'create_proforma', ['client_id' => $client->id, 'lines' => $lines])->json('result');
    expect($proforma['structuredContent']['type'])->toBe('proforma');

    expect(SalesInvoice::withoutGlobalScopes()->where('tenant_id', $this->tenant->id)->count())->toBe(2);

    $foreignClient = Contact::factory()->create(['tenant_id' => $this->other->id]);
    $refused = mcpTool($token, 'create_draft_invoice', ['client_id' => $foreignClient->id, 'lines' => $lines])->json('result');
    expect($refused['isError'])->toBeTrue();
});

test('search_clients_suppliers finds clients of the tenant only', function (): void {
    Contact::factory()->create(['tenant_id' => $this->tenant->id, 'company_name' => 'Rossi Impianti Srl']);
    Contact::factory()->create(['tenant_id' => $this->other->id, 'company_name' => 'Rossi Segreta Srl']);

    ['token' => $token] = mcpConnectionFor($this->tenant);
    $found = mcpTool($token, 'search_clients_suppliers', ['query' => 'rossi', 'kind' => 'client'])->json('result.structuredContent');

    expect(collect($found['results'])->pluck('name')->all())->toBe(['Rossi Impianti Srl']);
});

test('get_cashflow_summary and list_upcoming_f24_deadlines answer for the tenant', function (): void {
    $client = Contact::factory()->create(['tenant_id' => $this->tenant->id]);
    SalesInvoice::factory()->posted()->create(['tenant_id' => $this->tenant->id, 'contact_id' => $client->id, 'total_gross' => '1000.00', 'total_paid' => '400.00', 'payment_status' => 'partial', 'due_date' => now()->subDays(5)->toDateString()]);

    ['token' => $token] = mcpConnectionFor($this->tenant);

    $cash = mcpTool($token, 'get_cashflow_summary')->json('result.structuredContent');
    expect($cash['receivables']['EUR']['total'])->toBe('600.00')
        ->and($cash['receivables']['EUR']['overdue'])->toBe('600.00')
        ->and($cash['payables'])->toBe([]);

    $f24 = mcpTool($token, 'list_upcoming_f24_deadlines', ['days_ahead' => 30])->json('result');
    expect($f24['isError'])->toBeFalse()->and($f24['structuredContent']['count'])->toBe(0);
});

test('resources expose fiscal settings, numbering series and templates', function (): void {
    ['token' => $token] = mcpConnectionFor($this->tenant);

    $uris = collect(mcpCall($token, ['method' => 'resources/list'])->assertOk()->json('result.resources'))->pluck('uri');
    expect($uris->all())->toBe(['fatturafacile://settings/fiscal', 'fatturafacile://settings/numbering-series', 'fatturafacile://templates']);

    $fiscal = mcpCall($token, ['method' => 'resources/read', 'params' => ['uri' => 'fatturafacile://settings/fiscal']])->assertOk()->json('result.contents.0');
    expect($fiscal['mimeType'])->toBe('application/json')
        ->and(json_decode($fiscal['text'], true)['company']['legal_name'])->toBe('Alfa Srl');

    mcpCall($token, ['method' => 'resources/read', 'params' => ['uri' => 'fatturafacile://nope']])->assertJsonPath('error.code', -32002);
});

test('the endpoint is rate limited per connection', function (): void {
    config(['mcp_server.rate_limit_per_minute' => 2]);
    ['token' => $token] = mcpConnectionFor($this->tenant);

    mcpCall($token, ['method' => 'ping'])->assertOk();
    mcpCall($token, ['method' => 'ping'])->assertOk();
    mcpCall($token, ['method' => 'ping'])->assertStatus(429)->assertHeader('Retry-After');
});

test('the management API creates a connection with a one-time token and snippets, never exposing the hash', function (): void {
    actingAsMember($this->tenant);

    $created = $this->postJson('/api/v1/mcp/connections', ['name' => 'Claude of Mario', 'client_type' => 'claude_code', 'scopes' => ['read', 'write']])
        ->assertCreated()->json('data');

    expect($created['token'])->toStartWith('mcp_')
        ->and($created['snippets'])->toHaveKeys(['claude_desktop', 'claude_code', 'cursor', 'custom'])
        ->and($created['snippets']['claude_code']['content'])->toContain($created['token'])->toContain('/api/mcp')
        ->and($created['scopes'])->toBe(['read', 'write'])
        ->and($created['allowed_tools'])->toContain('create_draft_invoice')
        ->and($created)->not->toHaveKey('token_hash');

    $listed = $this->getJson('/api/v1/mcp/connections')->assertOk()->json('data.0');
    expect($listed)->not->toHaveKey('token')->and($listed['status'])->toBe('active');

    mcpCall($created['token'], ['method' => 'ping'])->assertOk();
});

test('the management API validates input, rotates and revokes tokens, and hides other tenants connections', function (): void {
    actingAsMember($this->tenant);

    $this->postJson('/api/v1/mcp/connections', ['name' => '', 'client_type' => 'unknown'])->assertUnprocessable()->assertJsonValidationErrors(['name', 'client_type']);
    $this->postJson('/api/v1/mcp/connections', ['name' => 'X', 'client_type' => 'custom', 'allowed_tools' => ['drop_database']])->assertUnprocessable()->assertJsonValidationErrors(['allowed_tools.0']);

    $created = $this->postJson('/api/v1/mcp/connections', ['name' => 'Cursor', 'client_type' => 'cursor'])->assertCreated()->json('data');
    $id = $created['id'];

    $this->putJson("/api/v1/mcp/connections/{$id}", ['allowed_tools' => ['search_invoices'], 'scopes' => ['read']])->assertOk()->assertJsonPath('data.allowed_tools', ['search_invoices']);
    expect(collect(mcpCall($created['token'], ['method' => 'tools/list'])->json('result.tools'))->pluck('name')->all())->toBe(['search_invoices']);

    $rotated = $this->postJson("/api/v1/mcp/connections/{$id}/rotate")->assertOk()->json('data');
    expect($rotated['token'])->not->toBe($created['token']);
    mcpCall($created['token'], ['method' => 'ping'])->assertUnauthorized();
    mcpCall($rotated['token'], ['method' => 'ping'])->assertOk();

    $this->deleteJson("/api/v1/mcp/connections/{$id}")->assertOk()->assertJsonPath('data.status', 'revoked');
    mcpCall($rotated['token'], ['method' => 'ping'])->assertUnauthorized();

    ['connection' => $foreign] = mcpConnectionFor($this->other);
    $this->putJson("/api/v1/mcp/connections/{$foreign->id}", ['name' => 'Hijack'])->assertNotFound();
    $this->deleteJson("/api/v1/mcp/connections/{$foreign->id}")->assertNotFound();
});

test('the catalogue lists tools with write flags and resources, and the audit log shows the calls of the tenant', function (): void {
    actingAsMember($this->tenant);
    ['token' => $token, 'connection' => $connection] = mcpConnectionFor($this->tenant, ['read', 'write']);
    ['token' => $foreignToken] = mcpConnectionFor($this->other);

    mcpTool($token, 'search_invoices', ['status' => 'posted'])->assertOk();
    mcpTool($foreignToken, 'search_invoices')->assertOk();
    mcpTool($token, 'get_invoice_details', ['invoice_id' => (string) Str::uuid()])->assertOk();

    $catalog = $this->getJson('/api/v1/mcp/catalog')->assertOk()->json('data');
    expect(collect($catalog['tools'])->firstWhere('name', 'create_proforma')['is_write'])->toBeTrue()
        ->and(collect($catalog['tools'])->firstWhere('name', 'search_invoices')['is_write'])->toBeFalse()
        ->and($catalog['resources'])->toHaveCount(3)
        ->and($catalog['endpoint'])->toEndWith('/api/mcp');

    $log = $this->getJson('/api/v1/mcp/tool-calls')->assertOk()->json('data');
    expect($log)->toHaveCount(2)->and(collect($log)->pluck('connection_id')->unique()->all())->toBe([$connection->id]);

    expect($this->getJson('/api/v1/mcp/tool-calls?status=error')->json('data'))->toHaveCount(1)
        ->and($this->getJson('/api/v1/mcp/tool-calls?tool_name=search_invoices')->json('data.0.arguments'))->toBe(['status' => 'posted']);
});

test('only owners and admins reach the management API', function (): void {
    actingAsMember($this->tenant, 'sales');

    $this->getJson('/api/v1/mcp/connections')->assertForbidden();
    $this->postJson('/api/v1/mcp/connections', ['name' => 'X', 'client_type' => 'custom'])->assertForbidden();
});
