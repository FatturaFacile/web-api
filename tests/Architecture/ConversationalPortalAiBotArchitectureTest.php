<?php

declare(strict_types=1);

arch('the portal chatbot domain is pure: no HTTP layer, no Eloquent models, no application layer, no infrastructure and no database facade')
    ->expect('Modules\ConversationalPortalAiBot\Domain')
    ->not->toUse(['Modules\ConversationalPortalAiBot\Http', 'Modules\ConversationalPortalAiBot\Models', 'Modules\ConversationalPortalAiBot\Application', 'Modules\ConversationalPortalAiBot\Infrastructure', 'Illuminate\Database', 'Illuminate\Support\Facades\DB']);

arch('the portal chatbot controllers keep no database facade and go through the application layer, never the guards or the infrastructure')
    ->expect('Modules\ConversationalPortalAiBot\Http\Controllers')
    ->not->toUse(['Illuminate\Support\Facades\DB', 'Modules\ConversationalPortalAiBot\Domain\Services\PromptInjectionGuard', 'Modules\ConversationalPortalAiBot\Domain\Services\DeterministicFactGuardrail', 'Modules\ConversationalPortalAiBot\Domain\Services\HandoffSummaryBuilder', 'Modules\ConversationalPortalAiBot\Infrastructure']);

arch('the portal chatbot enums are enums')
    ->expect('Modules\ConversationalPortalAiBot\Domain\Enums')
    ->toBeEnums();

arch('the portal chatbot models are final enterprise models')
    ->expect('Modules\ConversationalPortalAiBot\Models')
    ->toBeFinal()
    ->toExtend('Enterprise\Foundation\Models\BaseEnterpriseModel');

arch('the portal chatbot requests and resources are final')
    ->expect(['Modules\ConversationalPortalAiBot\Http\Requests', 'Modules\ConversationalPortalAiBot\Http\Resources'])
    ->toBeFinal();

arch('the portal chatbot domain services are final')
    ->expect('Modules\ConversationalPortalAiBot\Domain\Services')
    ->toBeFinal();

arch('every tool of the bot implements the tool contract')
    ->expect('Modules\ConversationalPortalAiBot\Application\Tools')
    ->toImplement('Modules\ConversationalPortalAiBot\Application\Tools\BotTool')
    ->ignoring('Modules\ConversationalPortalAiBot\Application\Tools\BotTool');

arch('the chat completion drivers implement the gateway contract')
    ->expect('Modules\ConversationalPortalAiBot\Infrastructure\Gateways')
    ->toImplement('Modules\ConversationalPortalAiBot\Application\Contracts\AiChatCompletionGatewayInterface');

arch('the knowledge retrievers implement the retrieval contract')
    ->expect(['Modules\ConversationalPortalAiBot\Infrastructure\Knowledge\LexicalKnowledgeRetriever', 'Modules\ConversationalPortalAiBot\Infrastructure\Knowledge\DriverAwareKnowledgeRetriever'])
    ->toImplement('Modules\ConversationalPortalAiBot\Application\Contracts\KnowledgeRetriever');

test('the portal chatbot controllers never validate inline', function (): void {
    foreach (glob(dirname(__DIR__, 2).'/modules/95_ConversationalPortalAiBot/src/Http/Controllers/*.php') ?: [] as $file) {
        expect((string) file_get_contents($file))->not->toContain('->validate(');
    }
});

test('no tool takes the tenant, the account or the role from its arguments', function (): void {
    foreach (glob(dirname(__DIR__, 2).'/modules/95_ConversationalPortalAiBot/src/Application/Tools/*Tool.php') ?: [] as $file) {
        $source = (string) file_get_contents($file);

        expect($source)->not->toMatch('/\$arguments\[[\'"](tenant_id|account_id|customer_id|supplier_id|contact_id|party_role|user_id)[\'"]\]/')
            ->and($source)->not->toMatch('/[\'"](tenant_id|account_id|customer_id|supplier_id|contact_id|party_role)[\'"]\s*=>\s*\[\s*[\'"]type[\'"]/');
    }
});

test('every ERP query of a tool is scoped by the tenant of the security context', function (): void {
    foreach (['GetOrderAndShipmentStatusTool', 'CheckItemStockAndPricingTool', 'GetAccountStatementAndInvoicesTool', 'CreateSupportOrRmaTicketTool', 'BookServiceOrSalesAppointmentTool'] as $tool) {
        $source = (string) file_get_contents(dirname(__DIR__, 2).'/modules/95_ConversationalPortalAiBot/src/Application/Tools/'.$tool.'.php');

        expect($source)->toContain("where('tenant_id', \$actor->tenantId)");
    }
});

test('the tool matrix gives guests only the public tools', function (): void {
    $matrix = require dirname(__DIR__, 2).'/config/portal_chatbot.php';

    expect($matrix['tool_matrix']['guest'])->toBe(['check_item_stock_and_pricing', 'search_technical_docs_and_faqs'])->and($matrix['tool_matrix']['supplier'])->not->toContain('check_item_stock_and_pricing');
});

test('every class of the portal chatbot declares strict types and leaves no debug call', function (): void {
    $iterator = new RecursiveIteratorIterator(new RecursiveDirectoryIterator(dirname(__DIR__, 2).'/modules/95_ConversationalPortalAiBot', FilesystemIterator::SKIP_DOTS));

    foreach ($iterator as $file) {
        if (str_ends_with($file->getFilename(), '.php')) {
            $source = (string) file_get_contents($file->getPathname());

            expect($source)->toContain('declare(strict_types=1);')->and($source)->not->toMatch('/\b(dd|dump|ray|var_dump|print_r)\s*\(/');
        }
    }
});

test('the credentials and the webhook secret of a channel are encrypted at rest and hidden from serialization', function (): void {
    $model = (string) file_get_contents(dirname(__DIR__, 2).'/modules/95_ConversationalPortalAiBot/src/Models/ChatbotChannelConfig.php');

    expect($model)->toContain("'credentials' => 'encrypted:array'")->toContain("'webhook_secret' => 'encrypted'")->and($model)->toContain("\$hidden = ['credentials', 'webhook_secret']");
});

test('the migration enables row level security on PostgreSQL only', function (): void {
    $migration = (string) file_get_contents(dirname(__DIR__, 2).'/database/migrations/2028_01_29_000100_create_conversational_portal_ai_bot_mod307_tables.php');

    expect($migration)->toContain("DB::getDriverName() !== 'pgsql'")->toContain('ENABLE ROW LEVEL SECURITY')->toContain("current_setting('app.tenant_id', true)")->not->toContain('jsonb')->not->toContain('ILIKE');
});
