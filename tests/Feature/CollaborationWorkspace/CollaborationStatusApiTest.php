<?php

declare(strict_types=1);

use App\Models\Tenant;
use Modules\CollaborationWorkspace\Domain\Enums\PlatformType;
use Modules\CollaborationWorkspace\Models\CollaborationWorkspaceIntegration;

require_once __DIR__.'/../Treasury/TreasurySupport.php';

beforeEach(function (): void {
    $this->tenant = Tenant::create(['name' => 'Collab Alfa', 'legal_name' => 'Collab Alfa SA', 'country' => 'CH', 'default_currency' => 'CHF']);
    $this->otherTenant = Tenant::create(['name' => 'Collab Beta', 'legal_name' => 'Collab Beta SA', 'country' => 'CH', 'default_currency' => 'CHF']);
    $this->actor = treasuryActor($this, 'admin');
});

test('the status lists the workspaces of the active company only and never exposes the tokens', function (): void {
    treasuryInTenant($this->tenant, fn () => CollaborationWorkspaceIntegration::query()->create([
        'platform_type' => PlatformType::SlackApp->value, 'external_tenant_or_workspace_id' => 'T-ALFA', 'external_workspace_name' => 'Alfa Slack',
        'encrypted_oauth_tokens_json' => ['bot_token' => 'xoxb-secret-alfa'], 'is_active' => true,
    ]));
    treasuryInTenant($this->otherTenant, fn () => CollaborationWorkspaceIntegration::query()->create([
        'platform_type' => PlatformType::SlackApp->value, 'external_tenant_or_workspace_id' => 'T-BETA', 'external_workspace_name' => 'Beta Slack',
        'encrypted_oauth_tokens_json' => ['bot_token' => 'xoxb-secret-beta'], 'is_active' => true,
    ]));

    $response = $this->getJson('/api/v1/collaboration/status')->assertOk();
    $payload = json_encode($response->json());

    expect($response->json('data.integrations'))->toHaveCount(1)
        ->and($payload)->toContain('T-ALFA')
        ->not->toContain('T-BETA')
        ->not->toContain('xoxb-secret');
});
