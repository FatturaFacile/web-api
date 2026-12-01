<?php

declare(strict_types=1);

use App\Models\User;
use Modules\HumanResources\Actions\HcmDossierService;
use Modules\HumanResources\Models\Employee;
use Modules\HumanResources\Models\SwissWorkPermitProfile;
use Modules\HumanResources\Policies\EmployeeFieldMaskingPolicy;
use Modules\HumanResources\Services\FiscalIdentifierValidator;

it('evaluates Old vs New Frontaliere regime based on 17 July 2023 cutoff', function (): void {
    $service = new HcmDossierService(new FiscalIdentifierValidator);

    expect($service->evaluateCrossBorderRegime(\Illuminate\Support\Carbon::parse('2023-07-16'), true))
        ->toBe('OldFrontaliere_Pre17July2023')
        ->and($service->evaluateCrossBorderRegime(\Illuminate\Support\Carbon::parse('2023-07-17'), true))
        ->toBe('NewFrontaliere_Post17July2023')
        ->and($service->evaluateCrossBorderRegime(\Illuminate\Support\Carbon::parse('2023-07-16'), false))
        ->toBe('NotApplicable');
});

it('computes telework percentage and alert levels at 20% and 25% thresholds', function (): void {
    $profile = new SwissWorkPermitProfile([
        'annual_working_days_baseline' => 220,
        'remote_work_days_cap_percent' => 25.00,
        'remote_work_days_used_ytd' => 44.0,
    ]);

    expect($profile->teleworkPercentageYtd())->toBe(20.0)
        ->and($profile->teleworkAlertLevel())->toBe('warning');

    $profile->remote_work_days_used_ytd = 55.0;
    expect($profile->teleworkPercentageYtd())->toBe(25.0)
        ->and($profile->teleworkAlertLevel())->toBe('critical');
});

it('masks sensitive dossier fields for department managers', function (): void {
    $policy = new EmployeeFieldMaskingPolicy;
    $manager = Mockery::mock(User::class);
    $manager->shouldReceive('can')->with('hcm.dossier.view_sensitive')->andReturn(false);
    $manager->shouldReceive('can')->with('hcm.dossier.manage')->andReturn(false);
    $manager->shouldReceive('can')->with('hcm.dossier.view_team')->andReturn(true);
    $manager->id = 'manager-uuid';

    $employee = new Employee([
        'id' => 'emp-uuid',
        'tenant_id' => 'tenant-uuid',
        'user_id' => 'other-user-uuid',
        'employee_code' => 'EMP-001',
        'first_name' => 'Mario',
        'last_name' => 'Rossi',
        'iban' => 'CH9300762011623852957',
        'swiss_ahv_number' => '756.1234.5678.97',
    ]);

    $serialized = $policy->serializeDossier($employee, $manager);
    expect($serialized['access_level'])->toBe('manager_team')
        ->and($serialized['iban'])->toBe(EmployeeFieldMaskingPolicy::MASK)
        ->and($serialized['swiss_ahv_number'])->toBe(EmployeeFieldMaskingPolicy::MASK);
});
