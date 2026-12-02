<?php

declare(strict_types=1);

use Modules\ProjectPortfolio\Enums\BillingModel;
use Modules\ProjectPortfolio\Enums\PaDocumentType;
use Modules\ProjectPortfolio\Enums\ProjectStatus;
use Modules\ProjectPortfolio\Enums\ProjectType;
use Modules\ProjectPortfolio\Models\Project;
use Modules\ProjectPortfolio\Services\PaCupCigPropagationService;

require_once __DIR__.'/ProjectPortfolioSupport.php';

it('creates a project, captures baseline, and propagates PA CUP/CIG XML', function (): void {
    $tenant = ppfTenant('Portfolio Srl');
    ppfActAs($this, ppfMember($tenant, 'project_manager'), $tenant);

    $response = $this->postJson('/api/v1/project-portfolio', [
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

    $baselineResp = $this->postJson("/api/v1/project-portfolio/{$projectId}/baselines", [
        'name' => 'Baseline 1',
    ]);
    $baselineResp->assertCreated()->assertJsonPath('data.baseline_number', 1);

    /** @var Project $project */
    $project = Project::query()->findOrFail($projectId);
    expect((string) $project->tenant_id)->toBe($tenant->id);

    $xml = app(PaCupCigPropagationService::class)->buildFatturaPaXmlBlock($project);

    expect($xml)->toContain('<DatiContratto>')
        ->toContain('<CodiceCUP>J12B23000450001</CodiceCUP>')
        ->toContain('<CodiceCIG>Z9A3B4C5D6</CodiceCIG>');
});
