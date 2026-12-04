<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\File;
use Illuminate\Support\Str;

require_once __DIR__.'/../Compliance/ComplianceHelpers.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    $this->directory = sys_get_temp_dir().DIRECTORY_SEPARATOR.'openapi-'.Str::random(12);
    File::ensureDirectoryExists($this->directory);
    config(['api_keys.openapi_directory' => $this->directory]);
    $this->tenant = complianceTenant();
});

afterEach(function (): void {
    File::deleteDirectory($this->directory);
});

test('the OpenAPI document is served to owners and admins with an ETag for revalidation', function (): void {
    File::put($this->directory.'/api-docs.json', json_encode(['openapi' => '3.1.0', 'info' => ['title' => 'FatturaFacile API', 'version' => '1.0'], 'paths' => []]));
    actingAsMember($this->tenant);

    $response = $this->get('/api/v1/openapi.json')->assertOk();
    $etag = $response->headers->get('ETag');

    expect($etag)->not->toBeNull()
        ->and(json_decode(File::get($this->directory.'/api-docs.json'), true)['openapi'])->toBe('3.1.0')
        ->and($response->headers->get('Content-Type'))->toContain('application/json');

    $this->get('/api/v1/openapi.json', ['If-None-Match' => $etag])->assertStatus(304);
});

test('the YAML document is served the same way', function (): void {
    File::put($this->directory.'/api-docs.yaml', "openapi: 3.1.0\ninfo:\n  title: FatturaFacile API\n");
    actingAsMember($this->tenant);

    $this->get('/api/v1/openapi.yaml')->assertOk()->assertHeader('Content-Type', 'application/x-yaml');
});

test('a specification that has not been generated is a problem details 404', function (): void {
    actingAsMember($this->tenant);

    $this->getJson('/api/v1/openapi.json')->assertNotFound()->assertJsonPath('title', 'Not Found');
});

test('only authenticated owners and admins read the document', function (): void {
    File::put($this->directory.'/api-docs.json', '{"openapi":"3.1.0"}');

    $this->getJson('/api/v1/openapi.json')->assertUnauthorized();

    actingAsMember($this->tenant, 'sales');
    $this->getJson('/api/v1/openapi.json')->assertForbidden();
});

test('the generated specification is configured as OpenAPI 3.1', function (): void {
    expect(config('l5-swagger.defaults.scanOptions.open_api_spec_version'))->toBe('3.1.0');
});
