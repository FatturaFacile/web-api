<?php

declare(strict_types=1);

arch('the certified mail domain is pure: no HTTP layer, no Eloquent models, no application layer, no infrastructure and no database facade')
    ->expect('Modules\CertifiedMailNlpGateway\Domain')
    ->not->toUse(['Modules\CertifiedMailNlpGateway\Http', 'Modules\CertifiedMailNlpGateway\Models', 'Modules\CertifiedMailNlpGateway\Application', 'Modules\CertifiedMailNlpGateway\Infrastructure', 'Illuminate\Database', 'Illuminate\Support\Facades\DB']);

arch('the certified mail controllers keep no database facade and go through the application layer, never the domain services or the infrastructure')
    ->expect('Modules\CertifiedMailNlpGateway\Http\Controllers')
    ->not->toUse(['Illuminate\Support\Facades\DB', 'Modules\CertifiedMailNlpGateway\Domain\Services', 'Modules\CertifiedMailNlpGateway\Infrastructure\Connectors', 'Modules\CertifiedMailNlpGateway\Infrastructure\Crypto']);

arch('the certified mail enums are enums')
    ->expect('Modules\CertifiedMailNlpGateway\Domain\Enums')
    ->toBeEnums();

arch('the certified mail models are final enterprise models')
    ->expect('Modules\CertifiedMailNlpGateway\Models')
    ->toBeFinal()
    ->toExtend('Enterprise\Foundation\Models\BaseEnterpriseModel');

arch('the certified mail requests and resources are final')
    ->expect(['Modules\CertifiedMailNlpGateway\Http\Requests', 'Modules\CertifiedMailNlpGateway\Http\Resources'])
    ->toBeFinal();

arch('the certified mail domain services are final')
    ->expect('Modules\CertifiedMailNlpGateway\Domain\Services')
    ->toBeFinal();

arch('the connectors implement the connector contract')
    ->expect(['Modules\CertifiedMailNlpGateway\Infrastructure\Connectors\PecImapConnector', 'Modules\CertifiedMailNlpGateway\Infrastructure\Connectors\IncaMailPrivaSphereConnector'])
    ->toImplement('Modules\CertifiedMailNlpGateway\Application\Contracts\CertifiedMailConnector');

arch('the signature verifier and the NLP enhancer are bound to their contracts')
    ->expect('Modules\CertifiedMailNlpGateway\Infrastructure\Crypto\Pkcs7SignatureVerifier')->toImplement('Modules\CertifiedMailNlpGateway\Domain\Contracts\SignatureVerifier')
    ->and('Modules\CertifiedMailNlpGateway\Infrastructure\Nlp\NullNlpEnhancer')->toImplement('Modules\CertifiedMailNlpGateway\Domain\Contracts\NlpEnhancer');

test('the certified mail controllers never validate inline', function (): void {
    foreach (glob(dirname(__DIR__, 2).'/modules/95_CertifiedMailNlpGateway/src/Http/Controllers/*.php') ?: [] as $file) {
        expect((string) file_get_contents($file))->not->toContain('->validate(')->not->toContain('(Request $request');
    }
});

test('every class of the certified mail gateway declares strict types', function (): void {
    $iterator = new RecursiveIteratorIterator(new RecursiveDirectoryIterator(dirname(__DIR__, 2).'/modules/95_CertifiedMailNlpGateway', FilesystemIterator::SKIP_DOTS));

    foreach ($iterator as $file) {
        if (str_ends_with($file->getFilename(), '.php')) {
            expect((string) file_get_contents($file->getPathname()))->toContain('declare(strict_types=1);');
        }
    }
});

test('no debug call is left in the certified mail gateway', function (): void {
    $iterator = new RecursiveIteratorIterator(new RecursiveDirectoryIterator(dirname(__DIR__, 2).'/modules/95_CertifiedMailNlpGateway', FilesystemIterator::SKIP_DOTS));

    foreach ($iterator as $file) {
        if (str_ends_with($file->getFilename(), '.php')) {
            expect((string) file_get_contents($file->getPathname()))->not->toMatch('/\b(dd|dump|ray|var_dump|print_r)\s*\(/');
        }
    }
});

test('the credentials of a mailbox are encrypted at rest and hidden from serialization', function (): void {
    $model = (string) file_get_contents(dirname(__DIR__, 2).'/modules/95_CertifiedMailNlpGateway/src/Models/CertifiedMailAccount.php');

    expect($model)->toContain("'password' => 'encrypted'")->toContain("'api_key' => 'encrypted'")->toContain("'organization_certificate' => 'encrypted'")
        ->and($model)->toContain("\$hidden = ['password', 'api_key', 'organization_certificate']");
});

test('every external connection goes through the outbound guard', function (): void {
    $root = dirname(__DIR__, 2).'/modules/95_CertifiedMailNlpGateway/src/Infrastructure/Connectors/';

    expect((string) file_get_contents($root.'SocketImapSessionFactory.php'))->toContain('inspectHost')
        ->and((string) file_get_contents($root.'IncaMailPrivaSphereConnector.php'))->toContain('->protect(')
        ->and((string) file_get_contents($root.'CertifiedSmtpSender.php'))->toContain('SmtpTransportFactory');
});
