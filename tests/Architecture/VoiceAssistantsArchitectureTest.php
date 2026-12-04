<?php

declare(strict_types=1);

arch('the voice domain is pure: no HTTP, models, application layer or database')
    ->expect('Modules\VoiceAssistants\Domain')
    ->not->toUse(['Modules\VoiceAssistants\Http', 'Modules\VoiceAssistants\Models', 'Modules\VoiceAssistants\Application', 'Illuminate\Database', 'Illuminate\Support\Facades\DB']);

arch('the voice controllers keep no database facade')
    ->expect('Modules\VoiceAssistants\Http\Controllers')
    ->not->toUse(['Illuminate\Support\Facades\DB']);

arch('the voice enums are enums')
    ->expect('Modules\VoiceAssistants\Domain\Enums')
    ->toBeEnums();

arch('the voice models are final enterprise models')
    ->expect('Modules\VoiceAssistants\Models')
    ->toBeFinal()
    ->toExtend('Enterprise\Foundation\Models\BaseEnterpriseModel');

arch('the foundation packages never depend on the voice module')
    ->expect('Enterprise')
    ->not->toUse('Modules\VoiceAssistants');

arch('the speech to text providers implement the provider contract')
    ->expect('Modules\VoiceAssistants\Speech\WhisperSpeechToTextProvider')->toImplement('Modules\VoiceAssistants\Application\Contracts\SpeechToTextProviderInterface')
    ->and('Modules\VoiceAssistants\Speech\GeminiSpeechToTextProvider')->toImplement('Modules\VoiceAssistants\Application\Contracts\SpeechToTextProviderInterface');

arch('every intent handler implements the intent handler contract')
    ->expect('Modules\VoiceAssistants\Application\Intents')
    ->toImplement('Modules\VoiceAssistants\Application\Contracts\VoiceIntentHandlerInterface')
    ->ignoring(['Modules\VoiceAssistants\Application\Intents\AbstractJobOrderIntentHandler']);

test('the voice controllers never validate inline', function (): void {
    foreach (glob(dirname(__DIR__, 2).'/modules/112_VoiceAssistants/src/Http/Controllers/*.php') ?: [] as $file) {
        expect((string) file_get_contents($file))->not->toContain('->validate(');
    }
});

test('every class of the voice module declares strict types', function (): void {
    $iterator = new RecursiveIteratorIterator(new RecursiveDirectoryIterator(dirname(__DIR__, 2).'/modules/112_VoiceAssistants', FilesystemIterator::SKIP_DOTS));

    foreach ($iterator as $file) {
        if (str_ends_with($file->getFilename(), '.php')) {
            expect((string) file_get_contents($file->getPathname()))->toContain('declare(strict_types=1);');
        }
    }
});

test('the voice migration is dialect agnostic and keeps no plain PIN column', function (): void {
    $migration = (string) file_get_contents(dirname(__DIR__, 2).'/database/migrations/2028_10_02_000100_create_voice_assistants_mod121_tables.php');

    expect($migration)->not->toContain('jsonb')->not->toContain('ILIKE')->not->toContain('DISTINCT ON')->toContain('voice_pin_hash');
});

test('the linking never exposes the PIN or the tokens', function (): void {
    $model = (string) file_get_contents(dirname(__DIR__, 2).'/modules/112_VoiceAssistants/src/Models/VoiceAssistantAccountLinking.php');

    expect($model)->toContain('voice_pin_hash')->toContain('auditExclude')->toContain('access_token_hash');
});
