<?php

declare(strict_types=1);

arch('the packaging domain is pure: no HTTP layer, no Eloquent models, no application layer and no database facade')
    ->expect('Modules\PackagingCompliance\Domain')
    ->not->toUse(['Modules\PackagingCompliance\Http', 'Modules\PackagingCompliance\Models', 'Modules\PackagingCompliance\Application', 'Illuminate\Database', 'Illuminate\Support\Facades']);

arch('the packaging domain does not depend on other modules')
    ->expect('Modules\PackagingCompliance\Domain')
    ->not->toUse(['Modules\Invoicing', 'Modules\Inventory', 'Modules\Logistics', 'Modules\SDI', 'App']);

arch('the packaging controllers keep no database facade and go through the application layer, never the domain services')
    ->expect('Modules\PackagingCompliance\Http\Controllers')
    ->not->toUse(['Illuminate\Support\Facades\DB', 'Modules\PackagingCompliance\Domain\Services']);

arch('the packaging enums are enums')
    ->expect('Modules\PackagingCompliance\Domain\Enums')
    ->toBeEnums()
    ->ignoring('Modules\PackagingCompliance\Domain\Enums\Concerns');

arch('the packaging models are final enterprise models')
    ->expect('Modules\PackagingCompliance\Models')
    ->toBeFinal()
    ->toExtend('Enterprise\Foundation\Models\BaseEnterpriseModel');

arch('the packaging requests, resources, value objects and strategies are final')
    ->expect(['Modules\PackagingCompliance\Http\Requests', 'Modules\PackagingCompliance\Http\Resources', 'Modules\PackagingCompliance\Domain\ValueObjects'])
    ->toBeFinal();

arch('the country strategies implement the compliance strategy contract')
    ->expect([
        'Modules\PackagingCompliance\Domain\Services\ItConaiContributoAmbientaleArt15CauzioniStrategy',
        'Modules\PackagingCompliance\Domain\Services\ChVrgTarSwicoSensInobatLeergutStrategy',
    ])
    ->toImplement('Modules\PackagingCompliance\Domain\Contracts\IEnvironmentalPackagingComplianceStrategy');

arch('the platform never depends on the packaging module: it only knows the line contributor contract')
    ->expect('App')
    ->not->toUse('Modules\PackagingCompliance');

arch('the invoicing module only knows the line contributor contract of the packaging module')
    ->expect('Modules\Invoicing')
    ->not->toUse('Modules\PackagingCompliance');
