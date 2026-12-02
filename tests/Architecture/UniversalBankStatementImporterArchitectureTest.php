<?php

declare(strict_types=1);

arch('the importer domain is pure: no HTTP controllers, no Eloquent models, no application layer and no database')
    ->expect('Modules\UniversalBankStatementImporter\Domain')
    ->not->toUse(['Modules\UniversalBankStatementImporter\Http', 'Modules\UniversalBankStatementImporter\Models', 'Modules\UniversalBankStatementImporter\Application', 'Illuminate\Database', 'Illuminate\Support\Facades\DB']);

arch('the controllers orchestrate only: no database facade and no models')
    ->expect('Modules\UniversalBankStatementImporter\Http\Controllers')
    ->not->toUse(['Illuminate\Support\Facades\DB', 'Modules\UniversalBankStatementImporter\Models']);

arch('the enumerations are backed enums')
    ->expect('Modules\UniversalBankStatementImporter\Domain\Enums')
    ->toBeEnums()
    ->ignoring('Modules\UniversalBankStatementImporter\Domain\Enums\Concerns');

arch('the models extend the enterprise base model')
    ->expect('Modules\UniversalBankStatementImporter\Models')
    ->toExtend('Enterprise\Foundation\Models\BaseEnterpriseModel');

arch('requests and resources live in the HTTP layer and are final')
    ->expect(['Modules\UniversalBankStatementImporter\Http\Requests', 'Modules\UniversalBankStatementImporter\Http\Resources'])
    ->toBeFinal()
    ->ignoring('Modules\UniversalBankStatementImporter\Http\Requests\Concerns');

arch('the module does not leak into the enterprise packages')
    ->expect('Enterprise')
    ->not->toUse('Modules\UniversalBankStatementImporter');

arch('no debug calls are left in the module')
    ->expect('Modules\UniversalBankStatementImporter')
    ->not->toUse(['dd', 'dump', 'ray', 'var_dump', 'print_r']);
