<?php

declare(strict_types=1);

use Modules\ProjectPortfolio\Enums\BillingModel;
use Modules\ProjectPortfolio\Enums\ProjectType;
use Modules\ProjectPortfolio\Models\Project;

require_once __DIR__.'/ProjectPortfolioSupport.php';

/**
 * Issue #694: the /api/v1/project-portfolio routes of the portfolio run behind auth:sanctum, tenant, locale and
 * module.access:projects, and every reference of a payload is checked against the active tenant.
 */
beforeEach(function (): void {
    $this->tenantA = ppfTenant('Alpha Srl');
    $this->tenantB = ppfTenant('Beta Srl');
    $this->projectA = ppfProject($this->tenantA, ['project_code' => 'ALPHA-1']);
    $this->projectB = ppfProject($this->tenantB, ['project_code' => 'BETA-1']);
    $this->nodeB = ppfNode($this->tenantB, $this->projectB);

    // Real records of both projects: the route binding runs before module.access, so a made-up id would answer 404.
    $nodeA2 = ppfNode($this->tenantA, $this->projectA, 'A2');
    $nodeB2 = ppfNode($this->tenantB, $this->projectB, 'B2');
    $this->idsA = [
        '{project}' => (string) $this->projectA->id,
        '{node}' => (string) ppfNode($this->tenantA, $this->projectA, 'A1')->id,
        '{dependency}' => (string) ppfDependency($this->tenantA, $this->projectA, ppfNode($this->tenantA, $this->projectA, 'A0'), $nodeA2)->id,
        '{baseline}' => (string) ppfBaseline($this->tenantA, $this->projectA)->id,
    ];
    $this->idsB = [
        '{project}' => (string) $this->projectB->id,
        '{node}' => (string) $this->nodeB->id,
        '{dependency}' => (string) ppfDependency($this->tenantB, $this->projectB, $this->nodeB, $nodeB2)->id,
        '{baseline}' => (string) ppfBaseline($this->tenantB, $this->projectB)->id,
    ];
});

/**
 * Every route of the module: method, URI template and whether it reads. Ids are real so the 4xx comes from the
 * middleware, not from a missing record.
 *
 * @return array<string, array{0: string, 1: string}>
 */
dataset('portfolio routes', [
    'portfolio' => ['GET', '/api/v1/project-portfolio'],
    'templates' => ['GET', '/api/v1/project-portfolio/templates'],
    'create' => ['POST', '/api/v1/project-portfolio'],
    'instantiate' => ['POST', '/api/v1/project-portfolio/templates/{project}/instantiate'],
    'show' => ['GET', '/api/v1/project-portfolio/{project}'],
    'update' => ['PUT', '/api/v1/project-portfolio/{project}'],
    'delete' => ['DELETE', '/api/v1/project-portfolio/{project}'],
    'recalculate' => ['POST', '/api/v1/project-portfolio/{project}/recalculate-cpm'],
    'node create' => ['POST', '/api/v1/project-portfolio/{project}/wbs-nodes'],
    'node update' => ['PUT', '/api/v1/project-portfolio/{project}/wbs-nodes/{node}'],
    'node move' => ['POST', '/api/v1/project-portfolio/{project}/wbs-nodes/{node}/move'],
    'node delete' => ['DELETE', '/api/v1/project-portfolio/{project}/wbs-nodes/{node}'],
    'dependency create' => ['POST', '/api/v1/project-portfolio/{project}/dependencies'],
    'dependency update' => ['PUT', '/api/v1/project-portfolio/{project}/dependencies/{dependency}'],
    'dependency delete' => ['DELETE', '/api/v1/project-portfolio/{project}/dependencies/{dependency}'],
    'baseline create' => ['POST', '/api/v1/project-portfolio/{project}/baselines'],
    'baseline variance' => ['GET', '/api/v1/project-portfolio/{project}/baselines/{baseline}/variance'],
]);

/**
 * @param  array<string, string>  $ids
 */
function ppfUri(string $template, array $ids): string
{
    return strtr($template, $ids);
}

it('rejects an unauthenticated request with 401', function (string $method, string $uri): void {
    $this->json($method, ppfUri($uri, $this->idsA))->assertUnauthorized();
})->with('portfolio routes');

it('refuses a member of tenant A that names tenant B with 403', function (string $method, string $uri): void {
    // The tenant middleware refuses the membership before any controller or record is reached.
    ppfActAs($this, ppfMember($this->tenantA, 'owner'), $this->tenantA);
    $this->withHeader('X-Tenant-Id', $this->tenantB->id);

    $this->json($method, ppfUri($uri, $this->idsB), [])->assertForbidden();
})->with('portfolio routes');

it('refuses every route when the projects module is closed to the member with 403', function (string $method, string $uri): void {
    ppfActAs($this, ppfMember($this->tenantA, 'member', ['deny:projects']), $this->tenantA);

    $this->json($method, ppfUri($uri, $this->idsA), [])->assertForbidden();
})->with('portfolio routes');

it('lets a read-only role read and refuses its writes with 403', function (): void {
    ppfActAs($this, ppfMember($this->tenantA, 'accountant'), $this->tenantA);

    $this->getJson('/api/v1/project-portfolio')->assertOk();
    $this->getJson("/api/v1/project-portfolio/{$this->projectA->id}")->assertOk();

    $this->postJson('/api/v1/project-portfolio', ['project_code' => 'X-1'])->assertForbidden();
    $this->putJson("/api/v1/project-portfolio/{$this->projectA->id}", ['name' => 'Renamed'])->assertForbidden();
    $this->deleteJson("/api/v1/project-portfolio/{$this->projectA->id}")->assertForbidden();
    $this->postJson("/api/v1/project-portfolio/{$this->projectA->id}/recalculate-cpm")->assertForbidden();
    $this->postJson("/api/v1/project-portfolio/{$this->projectA->id}/baselines", ['name' => 'B'])->assertForbidden();

    expect(Project::query()->find($this->projectA->id)?->name)->not->toBe('Renamed');
});

it('grants a write role the module through a granular permission', function (): void {
    ppfActAs($this, ppfMember($this->tenantA, 'accountant', ['projects.write']), $this->tenantA);

    $this->putJson("/api/v1/project-portfolio/{$this->projectA->id}", ['name' => 'Renamed by grant'])->assertOk();
});

it('hides the project of another tenant from a member of the active tenant', function (): void {
    ppfActAs($this, ppfMember($this->tenantA, 'owner'), $this->tenantA);

    $this->getJson("/api/v1/project-portfolio/{$this->projectB->id}")->assertNotFound();
    $this->putJson("/api/v1/project-portfolio/{$this->projectB->id}", ['name' => 'Hijacked'])->assertNotFound();
    $this->deleteJson("/api/v1/project-portfolio/{$this->projectB->id}")->assertNotFound();
    $this->postJson("/api/v1/project-portfolio/{$this->projectB->id}/recalculate-cpm")->assertNotFound();
    $this->postJson("/api/v1/project-portfolio/{$this->projectB->id}/wbs-nodes", ['title' => 'T', 'node_type' => 'Phase'])->assertNotFound();
    $this->postJson("/api/v1/project-portfolio/{$this->projectB->id}/baselines", ['name' => 'B'])->assertNotFound();

    expect(Project::withoutGlobalScopes()->find($this->projectB->id)?->name)->toBe($this->projectB->name);
});

it('lists only the projects of the active tenant', function (): void {
    ppfActAs($this, ppfMember($this->tenantA, 'member'), $this->tenantA);

    $codes = collect($this->getJson('/api/v1/project-portfolio')->assertOk()->json('data.projects'))->pluck('project_code')->all();

    expect($codes)->toContain('ALPHA-1')->not->toContain('BETA-1');
});

it('creates, reads, updates and deletes a project of the active tenant', function (): void {
    ppfActAs($this, ppfMember($this->tenantA, 'project_manager'), $this->tenantA);

    $id = (string) $this->postJson('/api/v1/project-portfolio', [
        'project_code' => 'ALPHA-2',
        'name' => 'Second',
        'project_type' => ProjectType::ClientBillable->value,
        'billing_model' => BillingModel::SalProgress->value,
    ])->assertCreated()->json('data.id');

    expect((string) Project::query()->findOrFail($id)->tenant_id)->toBe($this->tenantA->id);

    $this->getJson("/api/v1/project-portfolio/{$id}")->assertOk()->assertJsonPath('data.project.project_code', 'ALPHA-2');
    $this->putJson("/api/v1/project-portfolio/{$id}", ['name' => 'Second v2'])->assertOk()->assertJsonPath('data.name', 'Second v2');
    $this->deleteJson("/api/v1/project-portfolio/{$id}")->assertOk();
    $this->getJson("/api/v1/project-portfolio/{$id}")->assertNotFound();
});

it('ignores a tenant_id sent in the payload', function (): void {
    ppfActAs($this, ppfMember($this->tenantA, 'owner'), $this->tenantA);

    $id = (string) $this->postJson('/api/v1/project-portfolio', [
        'tenant_id' => $this->tenantB->id,
        'project_code' => 'ALPHA-3',
        'name' => 'Third',
        'project_type' => ProjectType::ClientBillable->value,
        'billing_model' => BillingModel::SalProgress->value,
    ])->assertCreated()->json('data.id');

    $this->putJson("/api/v1/project-portfolio/{$id}", ['tenant_id' => $this->tenantB->id, 'name' => 'Third v2'])->assertOk();

    expect((string) Project::query()->findOrFail($id)->tenant_id)->toBe($this->tenantA->id);
});

it('refuses ids of another tenant as references of a project (cross-tenant id injection)', function (): void {
    ppfActAs($this, ppfMember($this->tenantA, 'owner'), $this->tenantA);
    $foreignCustomer = ppfContact($this->tenantB, 'Beta Customer');
    $foreignMember = ppfMember($this->tenantB, 'member');
    $ownCustomer = ppfContact($this->tenantA, 'Alpha Customer');
    $ownMember = ppfMember($this->tenantA, 'member');

    $payload = [
        'project_code' => 'ALPHA-4',
        'name' => 'Injection',
        'project_type' => ProjectType::ClientBillable->value,
        'billing_model' => BillingModel::SalProgress->value,
    ];

    $this->postJson('/api/v1/project-portfolio', [...$payload, 'customer_id' => $foreignCustomer->id])
        ->assertUnprocessable()->assertJsonValidationErrors('customer_id');
    $this->postJson('/api/v1/project-portfolio', [...$payload, 'project_manager_id' => $foreignMember->id])
        ->assertUnprocessable()->assertJsonValidationErrors('project_manager_id');
    $this->putJson("/api/v1/project-portfolio/{$this->projectA->id}", ['customer_id' => $foreignCustomer->id])
        ->assertUnprocessable()->assertJsonValidationErrors('customer_id');
    $this->putJson("/api/v1/project-portfolio/{$this->projectA->id}", ['project_manager_id' => $foreignMember->id])
        ->assertUnprocessable()->assertJsonValidationErrors('project_manager_id');

    $this->postJson('/api/v1/project-portfolio', [...$payload, 'customer_id' => $ownCustomer->id, 'project_manager_id' => $ownMember->id])
        ->assertCreated();
});

it('does not let a project code collide inside a tenant but allows it across tenants', function (): void {
    ppfActAs($this, ppfMember($this->tenantA, 'owner'), $this->tenantA);
    $payload = ['name' => 'Dup', 'project_type' => ProjectType::ClientBillable->value, 'billing_model' => BillingModel::SalProgress->value];

    $this->postJson('/api/v1/project-portfolio', [...$payload, 'project_code' => 'ALPHA-1'])->assertUnprocessable()->assertJsonValidationErrors('project_code');
    $this->postJson('/api/v1/project-portfolio', [...$payload, 'project_code' => 'BETA-1'])->assertCreated();
    $this->putJson("/api/v1/project-portfolio/{$this->projectA->id}", ['project_code' => 'ALPHA-1'])->assertOk();
});

it('refuses ids of another tenant or project as WBS parents and dependency ends', function (): void {
    ppfActAs($this, ppfMember($this->tenantA, 'owner'), $this->tenantA);
    $nodeA = ppfNode($this->tenantA, $this->projectA, 'A1');
    $otherProjectA = ppfProject($this->tenantA, ['project_code' => 'ALPHA-5']);
    $nodeOfOtherProject = ppfNode($this->tenantA, $otherProjectA, 'Other');

    $url = "/api/v1/project-portfolio/{$this->projectA->id}";

    // Parent of another tenant and of another project of the same tenant.
    $this->postJson("{$url}/wbs-nodes", ['title' => 'X', 'node_type' => 'Phase', 'parent_node_id' => $this->nodeB->id])
        ->assertUnprocessable()->assertJsonValidationErrors('parent_node_id');
    $this->postJson("{$url}/wbs-nodes", ['title' => 'X', 'node_type' => 'Phase', 'parent_node_id' => $nodeOfOtherProject->id])
        ->assertUnprocessable()->assertJsonValidationErrors('parent_node_id');
    $this->putJson("{$url}/wbs-nodes/{$nodeA->id}", ['parent_node_id' => $this->nodeB->id])
        ->assertUnprocessable()->assertJsonValidationErrors('parent_node_id');
    $this->putJson("{$url}/wbs-nodes/{$nodeA->id}", ['parent_node_id' => $nodeA->id])
        ->assertUnprocessable()->assertJsonValidationErrors('parent_node_id');
    $this->postJson("{$url}/wbs-nodes/{$nodeA->id}/move", ['parent_node_id' => $this->nodeB->id])
        ->assertUnprocessable()->assertJsonValidationErrors('parent_node_id');
    $this->postJson("{$url}/wbs-nodes/{$nodeA->id}/move", ['parent_node_id' => $nodeOfOtherProject->id])
        ->assertUnprocessable()->assertJsonValidationErrors('parent_node_id');

    // Assignee of another tenant.
    $this->postJson("{$url}/wbs-nodes", ['title' => 'X', 'node_type' => 'Phase', 'assignee_id' => ppfMember($this->tenantB, 'member')->id])
        ->assertUnprocessable()->assertJsonValidationErrors('assignee_id');

    // Dependency ends of another tenant and of another project.
    $this->postJson("{$url}/dependencies", ['predecessor_node_id' => $nodeA->id, 'successor_node_id' => $this->nodeB->id])
        ->assertUnprocessable()->assertJsonValidationErrors('successor_node_id');
    $this->postJson("{$url}/dependencies", ['predecessor_node_id' => $nodeOfOtherProject->id, 'successor_node_id' => $nodeA->id])
        ->assertUnprocessable()->assertJsonValidationErrors('predecessor_node_id');
});

it('does not reach a node, dependency or baseline of another project through the URL of this one', function (): void {
    ppfActAs($this, ppfMember($this->tenantA, 'owner'), $this->tenantA);
    $otherProject = ppfProject($this->tenantA, ['project_code' => 'ALPHA-6']);
    $otherNode = ppfNode($this->tenantA, $otherProject, 'Other');
    $otherNode2 = ppfNode($this->tenantA, $otherProject, 'Other 2');

    $otherDependencyId = (string) $this->postJson("/api/v1/project-portfolio/{$otherProject->id}/dependencies", [
        'predecessor_node_id' => $otherNode->id,
        'successor_node_id' => $otherNode2->id,
    ])->assertCreated()->json('data.id');
    $otherBaselineId = (string) $this->postJson("/api/v1/project-portfolio/{$otherProject->id}/baselines", ['name' => 'B'])->assertCreated()->json('data.id');

    $url = "/api/v1/project-portfolio/{$this->projectA->id}";

    $this->putJson("{$url}/wbs-nodes/{$otherNode->id}", ['title' => 'Hijacked'])->assertNotFound();
    $this->postJson("{$url}/wbs-nodes/{$otherNode->id}/move", ['sort_order' => 9])->assertNotFound();
    $this->deleteJson("{$url}/wbs-nodes/{$otherNode->id}")->assertNotFound();
    $this->putJson("{$url}/dependencies/{$otherDependencyId}", ['lag_days' => 5])->assertNotFound();
    $this->deleteJson("{$url}/dependencies/{$otherDependencyId}")->assertNotFound();
    $this->getJson("{$url}/baselines/{$otherBaselineId}/variance")->assertNotFound();

    // The node of the project of another tenant is not even visible.
    $this->putJson("{$url}/wbs-nodes/{$this->nodeB->id}", ['title' => 'Hijacked'])->assertNotFound();
    $this->deleteJson("{$url}/wbs-nodes/{$this->nodeB->id}")->assertNotFound();

    $this->putJson("/api/v1/project-portfolio/{$otherProject->id}/wbs-nodes/{$otherNode->id}", ['title' => 'Renamed'])->assertOk();
    $this->getJson("/api/v1/project-portfolio/{$otherProject->id}/baselines/{$otherBaselineId}/variance")->assertOk();
});

it('instantiates only templates of the active tenant', function (): void {
    ppfActAs($this, ppfMember($this->tenantA, 'owner'), $this->tenantA);
    $template = ppfProject($this->tenantA, ['project_code' => 'TPL-A', 'is_template' => true, 'template_name' => 'Tpl']);
    $foreignTemplate = ppfProject($this->tenantB, ['project_code' => 'TPL-B', 'is_template' => true, 'template_name' => 'Tpl B']);

    $this->postJson("/api/v1/project-portfolio/templates/{$template->id}/instantiate", ['project_code' => 'FROM-TPL'])
        ->assertCreated()->assertJsonPath('data.project_code', 'FROM-TPL');

    expect((string) Project::query()->where('project_code', 'FROM-TPL')->firstOrFail()->tenant_id)->toBe($this->tenantA->id);

    // A plain project is not a template; a template of another tenant does not exist for this one.
    $this->postJson("/api/v1/project-portfolio/templates/{$this->projectA->id}/instantiate", ['project_code' => 'NOT-TPL'])->assertNotFound();
    $this->postJson("/api/v1/project-portfolio/templates/{$foreignTemplate->id}/instantiate", ['project_code' => 'STOLEN'])->assertNotFound();
    $this->postJson("/api/v1/project-portfolio/templates/{$template->id}/instantiate", ['project_code' => 'INJ', 'customer_id' => ppfContact($this->tenantB, 'Beta Customer')->id])
        ->assertUnprocessable()->assertJsonValidationErrors('customer_id');
});
