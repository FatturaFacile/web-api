<?php

declare(strict_types=1);

arch('the IP domain is pure: no HTTP layer, no Eloquent models, no application layer and no database facade')
    ->expect('Modules\IntellectualProperty\Domain')
    ->not->toUse(['Modules\IntellectualProperty\Http', 'Modules\IntellectualProperty\Models', 'Modules\IntellectualProperty\Application', 'Illuminate\Database', 'Illuminate\Support\Facades\DB']);

arch('the IP controllers keep no database facade and never use the domain services')
    ->expect('Modules\IntellectualProperty\Http\Controllers')
    ->not->toUse(['Illuminate\Support\Facades\DB', 'Modules\IntellectualProperty\Domain\Services']);

arch('the IP enums are enums')
    ->expect('Modules\IntellectualProperty\Domain\Enums')
    ->toBeEnums()
    ->ignoring('Modules\IntellectualProperty\Domain\Enums\Concerns');

arch('the IP models are final enterprise models')
    ->expect('Modules\IntellectualProperty\Models')
    ->toBeFinal()
    ->toExtend('Enterprise\Foundation\Models\BaseEnterpriseModel');

arch('the IP requests, resources and domain services are final')
    ->expect(['Modules\IntellectualProperty\Http\Requests', 'Modules\IntellectualProperty\Http\Resources', 'Modules\IntellectualProperty\Domain\Services'])
    ->toBeFinal()
    ->ignoring(['Modules\IntellectualProperty\Http\Requests\Concerns', 'Modules\IntellectualProperty\Http\Resources\Concerns']);

test('the IP controllers never validate inline', function (): void {
    foreach (glob(dirname(__DIR__, 2).'/modules/108_IntellectualProperty/src/Http/Controllers/*.php') ?: [] as $file) {
        expect((string) file_get_contents($file))->not->toContain('->validate(');
    }
});
