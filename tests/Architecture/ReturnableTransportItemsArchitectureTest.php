<?php

declare(strict_types=1);

arch('the returnable transport items domain is pure: no HTTP layer, no application layer and no facades')
    ->expect('Modules\ReturnableTransportItems\Domain')
    ->not->toUse(['Modules\ReturnableTransportItems\Http', 'Modules\ReturnableTransportItems\Application', 'Illuminate\Support\Facades']);

arch('the controllers orchestrate only: no database facade and no domain services')
    ->expect('Modules\ReturnableTransportItems\Http\Controllers')
    ->not->toUse(['Illuminate\Support\Facades\DB', 'Modules\ReturnableTransportItems\Domain\Services']);

arch('the enumerations are backed enums')
    ->expect('Modules\ReturnableTransportItems\Domain\Enums')
    ->toBeEnums()
    ->ignoring('Modules\ReturnableTransportItems\Domain\Enums\Concerns');

arch('the models extend the enterprise base model')
    ->expect('Modules\ReturnableTransportItems\Models')
    ->toExtend('Enterprise\Foundation\Models\BaseEnterpriseModel');

arch('requests, resources, models, services and commands are final')
    ->expect([
        'Modules\ReturnableTransportItems\Http\Requests',
        'Modules\ReturnableTransportItems\Http\Resources',
        'Modules\ReturnableTransportItems\Models',
        'Modules\ReturnableTransportItems\Application',
        'Modules\ReturnableTransportItems\Console',
    ])
    ->toBeFinal();

arch('the module does not leak into the enterprise packages')
    ->expect('Enterprise')
    ->not->toUse('Modules\ReturnableTransportItems');

arch('no debug call is left in the module')
    ->expect(['dd', 'dump', 'ray', 'var_dump', 'print_r'])
    ->not->toBeUsedIn('Modules\ReturnableTransportItems');

arch('the module files declare strict types')
    ->expect('Modules\ReturnableTransportItems')
    ->toUseStrictTypes()
    ->ignoring('Modules\ReturnableTransportItems\Domain\Enums\Concerns');
