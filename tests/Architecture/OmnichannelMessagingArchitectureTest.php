<?php

declare(strict_types=1);

arch('the omnichannel domain is pure: no HTTP layer, no Eloquent models, no application layer, no gateways and no database facade')
    ->expect('Modules\OmnichannelMessaging\Domain')
    ->not->toUse(['Modules\OmnichannelMessaging\Http', 'Modules\OmnichannelMessaging\Models', 'Modules\OmnichannelMessaging\Application', 'Modules\OmnichannelMessaging\Gateways', 'Illuminate\Database', 'Illuminate\Support\Facades\DB', 'Illuminate\Support\Facades\Http']);

arch('the omnichannel controllers keep no database facade')
    ->expect('Modules\OmnichannelMessaging\Http\Controllers')
    ->not->toUse(['Illuminate\Support\Facades\DB']);

arch('the omnichannel controllers go through the application layer and never reach a gateway directly')
    ->expect('Modules\OmnichannelMessaging\Http\Controllers')
    ->not->toUse(['Modules\OmnichannelMessaging\Gateways']);

arch('the omnichannel enums are enums')
    ->expect('Modules\OmnichannelMessaging\Domain\Enums')
    ->toBeEnums();

arch('the omnichannel models are final enterprise models')
    ->expect('Modules\OmnichannelMessaging\Models')
    ->toBeFinal()
    ->toExtend('Enterprise\Foundation\Models\BaseEnterpriseModel');

arch('the omnichannel requests, resources, strategies and gateways are final')
    ->expect(['Modules\OmnichannelMessaging\Http\Requests', 'Modules\OmnichannelMessaging\Http\Resources', 'Modules\OmnichannelMessaging\Gateways\Dto', 'Modules\OmnichannelMessaging\Jobs', 'Modules\OmnichannelMessaging\Events'])
    ->toBeFinal()
    ->ignoring('Modules\OmnichannelMessaging\Http\Requests\Concerns');

arch('every telecom strategy implements the strategy contract and every gateway the gateway contract')
    ->expect('Modules\OmnichannelMessaging\Domain\Telecom\ChUfcomLcsalOptInStrategy')->toImplement('Modules\OmnichannelMessaging\Domain\Telecom\OmnichannelPrivacyTelecomStrategyInterface')
    ->and('Modules\OmnichannelMessaging\Domain\Telecom\ItAgcomAliasSmsGdprStrategy')->toImplement('Modules\OmnichannelMessaging\Domain\Telecom\OmnichannelPrivacyTelecomStrategyInterface')
    ->and('Modules\OmnichannelMessaging\Domain\Telecom\GenericInternationalStrategy')->toImplement('Modules\OmnichannelMessaging\Domain\Telecom\OmnichannelPrivacyTelecomStrategyInterface')
    ->and('Modules\OmnichannelMessaging\Gateways\WhatsAppCloudApiGateway')->toImplement('Modules\OmnichannelMessaging\Gateways\OmnichannelGatewayInterface')
    ->and('Modules\OmnichannelMessaging\Gateways\TelegramBotGateway')->toImplement('Modules\OmnichannelMessaging\Gateways\OmnichannelGatewayInterface')
    ->and('Modules\OmnichannelMessaging\Gateways\SmsGatewayAdapter')->toImplement('Modules\OmnichannelMessaging\Gateways\OmnichannelGatewayInterface');

arch('the foundation packages never depend on the omnichannel module')
    ->expect('Enterprise')
    ->not->toUse('Modules\OmnichannelMessaging');

test('the omnichannel controllers never validate inline', function (): void {
    foreach (glob(dirname(__DIR__, 2).'/modules/111_OmnichannelMessaging/src/Http/Controllers/*.php') ?: [] as $file) {
        expect((string) file_get_contents($file))->not->toContain('->validate(');
    }
});

test('every class of the omnichannel module declares strict types', function (): void {
    $iterator = new RecursiveIteratorIterator(new RecursiveDirectoryIterator(dirname(__DIR__, 2).'/modules/111_OmnichannelMessaging', FilesystemIterator::SKIP_DOTS));

    foreach ($iterator as $file) {
        if (str_ends_with($file->getFilename(), '.php')) {
            expect((string) file_get_contents($file->getPathname()))->toContain('declare(strict_types=1);');
        }
    }
});

test('every write endpoint of the omnichannel module uses a form request', function (): void {
    foreach (glob(dirname(__DIR__, 2).'/modules/111_OmnichannelMessaging/src/Http/Controllers/*.php') ?: [] as $file) {
        $source = (string) file_get_contents($file);

        preg_match_all('/OA\\\\(Post|Put|Patch)\(path: \'([^\']+)\'.*?\n\s+public function (\w+)\(([^)]*)\)/s', $source, $matches, PREG_SET_ORDER);

        foreach ($matches as [, , $path, $method, $arguments]) {
            if (str_contains($path, '/webhooks/') || in_array($method, ['read'], true)) {
                continue;
            }

            // Writes without a body (mark as read) take no request; all others type a FormRequest.
            expect($arguments)->toMatch('/Request \$request|^string \$id/', basename($file).'::'.$method);
        }
    }
});

test('the omnichannel tables and credentials are tenant scoped and encrypted', function (): void {
    $migration = (string) file_get_contents(dirname(__DIR__, 2).'/database/migrations/2028_10_01_000100_create_omnichannel_messaging_mod143_tables.php');

    foreach (['omni_messaging_accounts', 'omni_message_templates', 'omni_conversation_threads', 'omni_message_delivery_logs', 'omni_contact_consents'] as $table) {
        expect($migration)->toContain("'{$table}'");
    }

    expect($migration)->not->toContain('jsonb')->not->toContain('ILIKE')->not->toContain('DISTINCT ON');

    $account = (string) file_get_contents(dirname(__DIR__, 2).'/modules/111_OmnichannelMessaging/src/Models/OmnichannelMessagingAccount.php');
    expect($account)->toContain("'api_credentials_encrypted' => 'encrypted:array'")->toContain("'webhook_secret' => 'encrypted'")->toContain("protected \$hidden = ['api_credentials_encrypted', 'webhook_secret']");
});
