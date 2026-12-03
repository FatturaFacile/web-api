<?php

declare(strict_types=1);

use App\Models\Tenant;
use App\Models\User;
use App\Services\Tenancy\TenantContext;
use Illuminate\Http\UploadedFile;
use Illuminate\Support\Str;
use Laravel\Sanctum\Sanctum;

/*
 * Helpers shared by the vault, restore, dossier, search, capture and OCR tests of the DMS (issue 210). Loaded with
 * require_once so a test file works on its own, in a parallel worker too.
 */

if (! function_exists('dsxMember')) {
    function dsxMember(Tenant $tenant, string $role): User
    {
        $user = User::create(['name' => $role, 'email' => Str::uuid().'@example.com', 'password' => 'secret123']);
        $user->tenants()->attach($tenant->id, ['id' => (string) Str::uuid(), 'role' => $role]);

        return $user;
    }
}

if (! function_exists('dsxActAs')) {
    function dsxActAs(User $user, Tenant $tenant): void
    {
        app(TenantContext::class)->clear();
        Sanctum::actingAs($user);
        test()->withHeader('X-Tenant-Id', $tenant->id);
    }
}

if (! function_exists('dsxUpload')) {
    /**
     * @param  array<string, mixed>  $extra
     */
    function dsxUpload(string $title = 'Contract', string $content = 'first content', array $extra = [], string $name = 'contract.txt'): string
    {
        return test()->post('/api/v1/dms/documents', [
            'title' => $title,
            'file' => UploadedFile::fake()->createWithContent($name, $content),
            ...$extra,
        ], ['Accept' => 'application/json'])->assertCreated()->json('data.id');
    }
}
