<?php

declare(strict_types=1);

use App\Models\Contact;
use App\Models\Tenant;
use App\Models\User;
use App\Services\Tenancy\TenantContext;
use Illuminate\Support\Str;
use Laravel\Sanctum\Sanctum;
use Modules\ProjectPortfolio\Enums\BillingModel;
use Modules\ProjectPortfolio\Enums\DependencyType;
use Modules\ProjectPortfolio\Enums\ProjectStatus;
use Modules\ProjectPortfolio\Enums\ProjectType;
use Modules\ProjectPortfolio\Enums\WbsNodeType;
use Modules\ProjectPortfolio\Models\Project;
use Modules\ProjectPortfolio\Models\ProjectBaseline;
use Modules\ProjectPortfolio\Models\TaskDependency;
use Modules\ProjectPortfolio\Models\WbsNode;

/**
 * Builders of the project portfolio tests (Mod 078): companies with members of a role, signed in on a company, and the
 * records of a company created from the outside (another tenant's data).
 */
function ppfTenant(string $name): Tenant
{
    return Tenant::create(['name' => $name, 'legal_name' => $name, 'country' => 'IT', 'default_currency' => 'EUR']);
}

/**
 * A member of a company with a role (and optional granular permissions), not signed in yet.
 *
 * @param  list<string>  $permissions
 */
function ppfMember(Tenant $tenant, string $role, array $permissions = []): User
{
    $user = User::create(['name' => ucfirst($role), 'email' => Str::uuid().'@example.com', 'password' => 'secret123', 'locale' => 'en']);
    $user->tenants()->attach($tenant->id, ['id' => (string) Str::uuid(), 'role' => $role, 'permissions' => json_encode($permissions)]);

    return $user;
}

/**
 * Signs the user in for the next requests, on the given company.
 */
function ppfActAs(object $test, User $user, Tenant $tenant): void
{
    Sanctum::actingAs($user);
    $test->withHeader('X-Tenant-Id', $tenant->id);
    app(TenantContext::class)->setTenant($tenant);
}

/**
 * @param  array<string, mixed>  $attributes
 */
function ppfProject(Tenant $tenant, array $attributes = []): Project
{
    return app(TenantContext::class)->runWithTenant($tenant, fn (): Project => Project::query()->create(array_merge([
        'tenant_id' => $tenant->id,
        'project_code' => 'PRJ-'.strtoupper(Str::random(8)),
        'name' => 'Project '.Str::random(4),
        'project_type' => ProjectType::ClientBillable,
        'billing_model' => BillingModel::SalProgress,
        'status' => ProjectStatus::Active,
    ], $attributes)));
}

function ppfNode(Tenant $tenant, Project $project, string $title = 'Task'): WbsNode
{
    return app(TenantContext::class)->runWithTenant($tenant, fn (): WbsNode => WbsNode::query()->create([
        'tenant_id' => $tenant->id,
        'project_id' => $project->id,
        'wbs_code' => '1',
        'sort_order' => 1,
        'title' => $title,
        'node_type' => WbsNodeType::WorkPackage,
    ]));
}

function ppfDependency(Tenant $tenant, Project $project, WbsNode $predecessor, WbsNode $successor): TaskDependency
{
    return app(TenantContext::class)->runWithTenant($tenant, fn (): TaskDependency => TaskDependency::query()->create([
        'tenant_id' => $tenant->id,
        'project_id' => $project->id,
        'predecessor_node_id' => $predecessor->id,
        'successor_node_id' => $successor->id,
        'dependency_type' => DependencyType::FS,
        'lag_days' => 0,
    ]));
}

function ppfBaseline(Tenant $tenant, Project $project): ProjectBaseline
{
    return app(TenantContext::class)->runWithTenant($tenant, fn (): ProjectBaseline => ProjectBaseline::query()->create([
        'tenant_id' => $tenant->id,
        'project_id' => $project->id,
        'baseline_number' => 1,
        'name' => 'Baseline 1',
        'captured_at' => now(),
        'snapshot_json' => ['nodes' => []],
    ]));
}

function ppfContact(Tenant $tenant, string $name): Contact
{
    return app(TenantContext::class)->runWithTenant($tenant, fn (): Contact => Contact::create([
        'tenant_id' => $tenant->id, 'company_name' => $name, 'email' => Str::slug($name).'@example.com', 'type' => 'customer', 'country' => 'IT',
    ]));
}
