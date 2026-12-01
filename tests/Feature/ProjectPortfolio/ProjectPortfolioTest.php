<?php

declare(strict_types=1);

use App\Models\User;
use Illuminate\Support\Str;
use Modules\ProjectPortfolio\Enums\BillingModel;
use Modules\ProjectPortfolio\Enums\PaDocumentType;
use Modules\ProjectPortfolio\Enums\ProjectStatus;
use Modules\ProjectPortfolio\Enums\ProjectType;
use Modules\ProjectPortfolio\Models\Project;
use Modules\ProjectPortfolio\Services\PaCupCigPropagationService;

it('creates a project, captures baseline, and propagates PA CUP/CIG XML', function (): void {
    $tenantId = (string) Str::uuid();
    $user = User::factory()->create(['tenant_id' => $tenantId]);

    $response = $this->actingAs($user, 'sanctum')->postJson('/api/v1/projects', [
        'project_code' => 'PRJ-PA-2026',
        'name' => 'PA Digitalization',
        'project_type' => ProjectType::ClientBillable->value,
        'billing_model' => BillingModel::SalProgress->value,
        'status' => ProjectStatus::Active->value,
        'cup_code' => 'J12B23000450001',
        'cig_code' => 'Z9A3B4C5D6',
        'contract_number' => 'CNT-2026-88',
        'pa_document_type' => PaDocumentType::DatiContratto->value,
    ]);

    $response->assertCreated()
        ->assertJsonPath('success', true)
        ->assertJsonPath('data.project_code', 'PRJ-PA-2026');

    $projectId = (string) $response->json('data.id');

    $baselineResp = $this->actingAs($user, 'sanctum')->postJson("/api/v1/projects/{$projectId}/baselines", [
        'name' => 'Baseline 1',
    ]);
    $baselineResp->assertCreated()->assertJsonPath('data.baseline_number', 1);

    /** @var Project $project */
    $project = Project::query()->findOrFail($projectId);
    $xml = app(PaCupCigPropagationService::class)->buildFatturaPaXmlBlock($project);

    expect($xml)->toContain('<DatiContratto>')
        ->toContain('<CodiceCUP>J12B23000450001</CodiceCUP>')
        ->toContain('<CodiceCIG>Z9A3B4C5D6</CodiceCIG>');
});
