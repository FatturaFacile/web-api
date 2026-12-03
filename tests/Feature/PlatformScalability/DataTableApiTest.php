<?php

declare(strict_types=1);

require_once __DIR__.'/ScaleSupport.php';

beforeEach(function (): void {
    psSetUp($this);

    foreach (range(1, 12) as $i) {
        psContact($this->tenant, ['company_name' => sprintf('Cliente %02d', $i), 'type' => $i % 2 === 0 ? 'supplier' : 'customer', 'email' => "c{$i}@alfa.test"]);
    }

    psContact($this->otherTenant, ['company_name' => 'Cliente Beta']);
});

test('the offset page has the total, the page count and only the rows of the tenant', function (): void {
    $response = $this->getJson(PS_API.'/data/contacts?per_page=5&sort=company_name&direction=asc')->assertOk();

    expect($response->json('meta'))->toMatchArray(['pagination' => 'offset', 'per_page' => 5, 'current_page' => 1, 'last_page' => 3, 'total' => 12, 'has_more' => true])
        ->and(collect($response->json('data'))->pluck('company_name')->all())->toBe(['Cliente 01', 'Cliente 02', 'Cliente 03', 'Cliente 04', 'Cliente 05']);
});

test('the page size is capped and the cap is a validation error', function (): void {
    $this->getJson(PS_API.'/data/contacts?per_page='.((int) config('scalability.streaming.max_page_size') + 1))->assertStatus(422);
});

test('cursor pagination walks the whole set without repeating or skipping a row', function (): void {
    $seen = [];
    $cursor = null;

    do {
        $response = $this->getJson(PS_API.'/data/contacts?pagination=cursor&per_page=5&sort=company_name&direction=asc'.($cursor !== null ? '&cursor='.urlencode($cursor) : ''))->assertOk();
        $seen = array_merge($seen, collect($response->json('data'))->pluck('id')->all());
        $cursor = $response->json('meta.next_cursor');
    } while ($cursor !== null);

    expect($seen)->toHaveCount(12)->and(array_unique($seen))->toHaveCount(12);
});

test('a page without total skips the count but still says whether another page exists', function (): void {
    $response = $this->getJson(PS_API.'/data/contacts?per_page=10&total=0')->assertOk();

    expect($response->json('meta.pagination'))->toBe('simple')->and($response->json('meta.has_more'))->toBeTrue()->and($response->json('meta'))->not->toHaveKey('total');
});

test('search matches case insensitively, escapes wildcards and respects the tenant', function (): void {
    expect($this->getJson(PS_API.'/data/contacts?search=CLIENTE 07')->assertOk()->json('meta.total'))->toBe(1)
        ->and($this->getJson(PS_API.'/data/contacts?search='.urlencode('%'))->assertOk()->json('meta.total'))->toBe(0)
        ->and($this->getJson(PS_API.'/data/contacts?search=beta')->assertOk()->json('meta.total'))->toBe(0);
});

test('only the whitelisted columns filter and sort, anything else is ignored and never reaches the SQL', function (): void {
    expect($this->getJson(PS_API.'/data/contacts?filter[type]=supplier')->assertOk()->json('meta.total'))->toBe(6)
        ->and($this->getJson(PS_API.'/data/contacts?filter[password]=x&sort=password;drop')->assertOk()->json('meta.total'))->toBe(12);
});

test('an unknown dataset is a 404 problem document', function (): void {
    $this->getJson(PS_API.'/data/secrets')->assertNotFound()->assertJsonPath('code', 'unknown_resource');
});

test('a member of the tenant reads the datasets of the modules open to members', function (): void {
    treasuryActAs($this, treasuryActor($this, 'member'), $this->tenant);

    $this->getJson(PS_API.'/data/contacts')->assertOk();
    $sources = $this->getJson(PS_API.'/data-sources')->assertOk()->json('data.sources');

    expect(collect($sources)->pluck('key')->all())->toContain('contacts');
});

test('the stream sends every row as the chosen format, without a page limit', function (): void {
    $csv = $this->get(PS_API.'/data/contacts/stream?format=csv&sort=company_name')->assertOk()->streamedContent();
    $lines = array_filter(explode("\n", trim($csv)));

    expect($lines)->toHaveCount(13)->and($csv)->not->toContain('Cliente Beta');

    $ndjson = $this->get(PS_API.'/data/contacts/stream?format=ndjson&filter[type]=supplier')->assertOk()->streamedContent();
    expect(array_filter(explode("\n", $ndjson)))->toHaveCount(6);
});

test('the stream announces a download and refuses a set above the synchronous ceiling', function (): void {
    $response = $this->get(PS_API.'/data/contacts/stream?format=csv')->assertOk();
    expect($response->headers->get('Content-Disposition'))->toContain('attachment; filename="contacts-')->and($response->headers->get('X-Accel-Buffering'))->toBe('no');

    config(['scalability.streaming.max_sync_rows' => 5]);
    $this->get(PS_API.'/data/contacts/stream?format=csv')->assertStatus(422)->assertJsonPath('code', 'stream_too_large');
});

test('the dashboard figures and the limits are served from the cache within a few statements', function (): void {
    $this->getJson(PS_API.'/dashboard-kpis')->assertOk();
    $second = $this->getJson(PS_API.'/dashboard-kpis')->assertOk();

    expect($second->json('data.contacts'))->toBe(12)
        ->and((int) $second->headers->get('X-Perf-Queries'))->toBeLessThanOrEqual((int) config('scalability.budgets.classes.cached.max_queries'));
});
