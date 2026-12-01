<?php

declare(strict_types=1);

arch('the multi-branch domain is pure: no HTTP layer, no Eloquent models, no application layer and no database facade')
    ->expect('Modules\MultiBranch\Domain')
    ->not->toUse(['Modules\MultiBranch\Http', 'Modules\MultiBranch\Models', 'Modules\MultiBranch\Application', 'Illuminate\Database', 'Illuminate\Support\Facades']);

arch('the controllers orchestrate only: no database facade and no domain services')
    ->expect('Modules\MultiBranch\Http\Controllers')
    ->not->toUse(['Illuminate\Support\Facades\DB', 'Modules\MultiBranch\Domain\Services']);

arch('the enumerations are backed enums')
    ->expect('Modules\MultiBranch\Domain\Enums')
    ->toBeEnums()
    ->ignoring('Modules\MultiBranch\Domain\Enums\Concerns');

arch('the compliance strategies implement the strategy contract')
    ->expect([
        'Modules\MultiBranch\Domain\Compliance\ChSuccursaleBurReeZefixStrategy',
        'Modules\MultiBranch\Domain\Compliance\ItUnitaLocaleReaSezionaliArt36Strategy',
    ])
    ->toImplement('Modules\MultiBranch\Domain\Compliance\IMultiBranchComplianceStrategy');

arch('the strategy contract is an interface')
    ->expect('Modules\MultiBranch\Domain\Compliance\IMultiBranchComplianceStrategy')
    ->toBeInterface();

arch('the models extend the enterprise base model')
    ->expect('Modules\MultiBranch\Models')
    ->toExtend('Enterprise\Foundation\Models\BaseEnterpriseModel');

arch('requests and resources live in the HTTP layer and are final')
    ->expect(['Modules\MultiBranch\Http\Requests', 'Modules\MultiBranch\Http\Resources'])
    ->toBeFinal();

arch('the commands and queries are immutable data carriers')
    ->expect(['Modules\MultiBranch\Application\Commands', 'Modules\MultiBranch\Application\Queries'])
    ->toBeReadonly();

arch('the module does not leak into the enterprise packages')
    ->expect('Enterprise')
    ->not->toUse('Modules\MultiBranch');
