<?php

declare(strict_types=1);

use Illuminate\Http\Client\ConnectionException;
use Illuminate\Http\Client\Request;
use Illuminate\Support\Facades\Http;
use Modules\AiOrchestrator\Domain\Enums\AiProvider;
use Modules\AiOrchestrator\Domain\Exceptions\ProviderFailedException;
use Modules\AiOrchestrator\Domain\Exceptions\ProviderTransientException;
use Modules\AiOrchestrator\Domain\ValueObjects\AiImage;
use Modules\AiOrchestrator\Domain\ValueObjects\AiPrompt;
use Modules\AiOrchestrator\Domain\ValueObjects\ProviderEndpoint;
use Modules\AiOrchestrator\Infrastructure\Drivers\AnthropicClaudeDriver;
use Modules\AiOrchestrator\Infrastructure\Drivers\GitHubCopilotModelsDriver;
use Modules\AiOrchestrator\Infrastructure\Drivers\GoogleGeminiDriver;
use Modules\AiOrchestrator\Infrastructure\Drivers\LocalOllamaDriver;
use Modules\AiOrchestrator\Infrastructure\Drivers\LocalVllmDriver;
use Modules\AiOrchestrator\Infrastructure\Drivers\OpenAiDriver;

/**
 * The wire format of every provider driver (Mod 119), against faked HTTP: no call leaves the test.
 */
function driverEndpoint(AiProvider $provider, string $model, ?string $base = null, ?string $key = 'test-key-9999'): ProviderEndpoint
{
    return new ProviderEndpoint($provider, $model, $base ?? $provider->defaultBaseUrl(), $key);
}

test('OpenAI chat completions carry the history, the key and the vision parts, and report the usage', function (): void {
    Http::fake(['api.openai.com/*' => Http::response(['choices' => [['message' => ['content' => 'Risposta']]], 'usage' => ['prompt_tokens' => 11, 'completion_tokens' => 4]])]);
    $prompt = new AiPrompt('Leggi', 'Sei un contabile', [['role' => 'user', 'content' => 'ciao'], ['role' => 'assistant', 'content' => 'salve']], [new AiImage('image/png', 'QUJD')], 0.1, 200);

    $response = (new OpenAiDriver)->chat(driverEndpoint(AiProvider::OpenAi, 'gpt-4o'), $prompt);

    expect($response->content)->toBe('Risposta')->and($response->inputTokens)->toBe(11)->and($response->outputTokens)->toBe(4);

    Http::assertSent(function (Request $request): bool {
        $body = $request->data();

        return $request->url() === 'https://api.openai.com/v1/chat/completions'
            && $request->hasHeader('Authorization', 'Bearer test-key-9999')
            && $body['model'] === 'gpt-4o' && $body['max_tokens'] === 200
            && $body['messages'][0] === ['role' => 'system', 'content' => 'Sei un contabile']
            && $body['messages'][2]['role'] === 'assistant'
            && $body['messages'][3]['content'][1]['image_url']['url'] === 'data:image/png;base64,QUJD';
    });
});

test('OpenAI embeddings return one vector per text', function (): void {
    Http::fake(['api.openai.com/*' => Http::response(['data' => [['embedding' => [0.1, 0.2]], ['embedding' => [0.3, 0.4]]], 'usage' => ['prompt_tokens' => 7]])]);

    $response = (new OpenAiDriver)->embed(driverEndpoint(AiProvider::OpenAi, 'text-embedding-3-small'), ['uno', 'due']);

    expect($response->embeddings)->toBe([[0.1, 0.2], [0.3, 0.4]])->and($response->inputTokens)->toBe(7);
    Http::assertSent(fn (Request $request): bool => $request->url() === 'https://api.openai.com/v1/embeddings' && $request->data()['input'] === ['uno', 'due']);
});

test('an Azure OpenAI endpoint also gets the key in its own header', function (): void {
    Http::fake(['*' => Http::response(['choices' => [['message' => ['content' => 'ok']]]])]);

    (new OpenAiDriver)->chat(driverEndpoint(AiProvider::OpenAi, 'gpt-4o', 'https://acme.openai.azure.com/openai/v1'), new AiPrompt('hi'));

    Http::assertSent(fn (Request $request): bool => $request->hasHeader('api-key', 'test-key-9999') && $request->hasHeader('Authorization', 'Bearer test-key-9999'));
});

test('GitHub Models use the inference endpoint and list the catalog for the handshake', function (): void {
    Http::fake([
        'models.github.ai/inference/*' => Http::response(['choices' => [['message' => ['content' => 'ciao']]]]),
        'models.github.ai/catalog/models' => Http::response([['id' => 'openai/gpt-4o'], ['id' => 'meta/llama-3.3-70b-instruct']]),
    ]);

    $driver = new GitHubCopilotModelsDriver;
    $chat = $driver->chat(driverEndpoint(AiProvider::GitHubCopilotModels, 'openai/gpt-4o'), new AiPrompt('hi'));
    $health = $driver->health(driverEndpoint(AiProvider::GitHubCopilotModels, 'openai/gpt-4o'));

    expect($chat->content)->toBe('ciao')->and($health->ok())->toBeTrue()->and($health->availableModels)->toContain('meta/llama-3.3-70b-instruct');
    Http::assertSent(fn (Request $request): bool => $request->url() === 'https://models.github.ai/inference/chat/completions');
});

test('a vLLM server is called on /v1 whatever the configured base', function (): void {
    Http::fake([
        'gpu01:8000/v1/chat/completions' => Http::response(['choices' => [['message' => ['content' => 'locale']]]]),
        'gpu01:8000/v1/models' => Http::response(['data' => [['id' => 'meta-llama/Llama-3.3-70B-Instruct']]]),
    ]);
    $endpoint = driverEndpoint(AiProvider::LocalVllm, 'meta-llama/Llama-3.3-70B-Instruct', 'http://gpu01:8000', null);

    expect((new LocalVllmDriver)->chat($endpoint, new AiPrompt('hi'))->content)->toBe('locale')
        ->and((new LocalVllmDriver)->health($endpoint)->ok())->toBeTrue();
    Http::assertSent(fn (Request $request): bool => ! $request->hasHeader('Authorization'));
});

test('Gemini sends the key in a header, the images inline and reads text and usage', function (): void {
    Http::fake(['generativelanguage.googleapis.com/*' => Http::response([
        'candidates' => [['content' => ['parts' => [['text' => 'Ciao '], ['text' => 'mondo']]]]],
        'usageMetadata' => ['promptTokenCount' => 9, 'candidatesTokenCount' => 3],
    ])]);
    $prompt = new AiPrompt('Estrai', 'Sei un OCR', [['role' => 'assistant', 'content' => 'pronto']], [new AiImage('image/jpeg', 'QUJD')], 0.0);

    $response = (new GoogleGeminiDriver)->chat(driverEndpoint(AiProvider::GoogleGemini, 'gemini-2.5-pro'), $prompt);

    expect($response->content)->toBe('Ciao mondo')->and($response->inputTokens)->toBe(9)->and($response->outputTokens)->toBe(3);

    Http::assertSent(function (Request $request): bool {
        $body = $request->data();

        return $request->url() === 'https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-pro:generateContent'
            && ! str_contains($request->url(), 'key=')
            && $request->hasHeader('x-goog-api-key', 'test-key-9999')
            && $body['systemInstruction']['parts'][0]['text'] === 'Sei un OCR'
            && $body['contents'][0]['role'] === 'model'
            && $body['contents'][1]['parts'][1]['inlineData'] === ['mimeType' => 'image/jpeg', 'data' => 'QUJD'];
    });
});

test('Gemini embeds a batch of texts', function (): void {
    Http::fake(['generativelanguage.googleapis.com/*' => Http::response(['embeddings' => [['values' => [0.5, 0.6]], ['values' => [0.7, 0.8]]]])]);

    $response = (new GoogleGeminiDriver)->embed(driverEndpoint(AiProvider::GoogleGemini, 'text-embedding-004'), ['a', 'b']);

    expect($response->embeddings)->toBe([[0.5, 0.6], [0.7, 0.8]]);
    Http::assertSent(fn (Request $request): bool => str_ends_with($request->url(), 'text-embedding-004:batchEmbedContents') && $request->data()['requests'][0]['model'] === 'models/text-embedding-004');
});

test('Claude uses the messages API with image blocks and has no embeddings', function (): void {
    Http::fake(['api.anthropic.com/*' => Http::response(['content' => [['type' => 'text', 'text' => 'Fatto']], 'usage' => ['input_tokens' => 21, 'output_tokens' => 5]])]);
    $prompt = new AiPrompt('Leggi', 'Sei un revisore', images: [new AiImage('image/png', 'QUJD')], temperature: 0.2);

    $response = (new AnthropicClaudeDriver)->chat(driverEndpoint(AiProvider::AnthropicClaude, 'claude-3-7-sonnet-latest'), $prompt);

    expect($response->content)->toBe('Fatto')->and($response->inputTokens)->toBe(21)->and($response->outputTokens)->toBe(5);

    Http::assertSent(function (Request $request): bool {
        $body = $request->data();

        return $request->url() === 'https://api.anthropic.com/v1/messages'
            && $request->hasHeader('x-api-key', 'test-key-9999') && $request->hasHeader('anthropic-version', '2023-06-01')
            && $body['system'] === 'Sei un revisore' && $body['max_tokens'] === 4096
            && $body['messages'][0]['content'][0]['source'] === ['type' => 'base64', 'media_type' => 'image/png', 'data' => 'QUJD'];
    });

    expect(fn () => (new AnthropicClaudeDriver)->embed(driverEndpoint(AiProvider::AnthropicClaude, 'claude'), ['x']))->toThrow(ProviderFailedException::class);
});

test('Ollama chats on /api/chat with images, embeds one text per call and lists its tags', function (): void {
    Http::fake([
        'gpu01:11434/api/chat' => Http::response(['message' => ['content' => 'locale'], 'prompt_eval_count' => 13, 'eval_count' => 6]),
        'gpu01:11434/api/embeddings' => Http::response(['embedding' => [0.1, 0.2, 0.3]]),
        'gpu01:11434/api/tags' => Http::response(['models' => [['name' => 'llama3.3:70b'], ['name' => 'nomic-embed-text:latest']]]),
    ]);
    $driver = new LocalOllamaDriver;
    $endpoint = driverEndpoint(AiProvider::LocalOllama, 'qwen2.5vl:7b', 'http://gpu01:11434', null);

    $chat = $driver->chat($endpoint, new AiPrompt('Leggi', 'sistema', images: [new AiImage('image/png', 'QUJD')]));
    $embed = $driver->embed($endpoint->withModel('nomic-embed-text'), ['uno', 'due']);
    $health = $driver->health($endpoint->withModel('nomic-embed-text'));

    expect($chat->content)->toBe('locale')->and($chat->inputTokens)->toBe(13)->and($chat->outputTokens)->toBe(6)
        ->and($embed->embeddings)->toHaveCount(2)
        ->and($health->ok())->toBeTrue()->and($health->availableModels)->toBe(['llama3.3:70b', 'nomic-embed-text:latest']);

    Http::assertSent(fn (Request $request): bool => str_ends_with($request->url(), '/api/chat') && $request->data()['stream'] === false && $request->data()['messages'][1]['images'] === ['QUJD']);
    Http::assertSentCount(4);
});

test('the handshake tells a missing model from an unreachable server and a rejected key', function (): void {
    Http::fake([
        'gpu01:11434/api/tags' => Http::response(['models' => [['name' => 'llama3.3:70b']]]),
        'api.openai.com/*' => Http::response(['error' => 'bad key sk-leak'], 401),
        'down:11434/*' => fn () => throw new ConnectionException('refused'),
    ]);

    $missing = (new LocalOllamaDriver)->health(driverEndpoint(AiProvider::LocalOllama, 'mistral-nemo', 'http://gpu01:11434', null));
    $rejected = (new OpenAiDriver)->health(driverEndpoint(AiProvider::OpenAi, 'gpt-4o'));
    $down = (new LocalOllamaDriver)->health(driverEndpoint(AiProvider::LocalOllama, 'llama3.3:70b', 'http://down:11434', null));

    expect($missing->reachable)->toBeTrue()->and($missing->modelAvailable)->toBeFalse()->and($missing->errorCode)->toBe('model_not_found')
        ->and($rejected->errorCode)->toBe('unauthorized')->and($rejected->ok())->toBeFalse()
        ->and($down->reachable)->toBeFalse()->and($down->errorCode)->toBe('unreachable');
});

test('rate limits, gateway errors and refused connections are transient; a rejected key or a missing model is final', function (): void {
    $endpoint = driverEndpoint(AiProvider::OpenAi, 'gpt-4o');
    $driver = new OpenAiDriver;

    foreach ([429, 502, 503, 504] as $status) {
        Http::fake(['*' => Http::response(['error' => 'x'], $status)]);
        expect(fn () => $driver->chat($endpoint, new AiPrompt('hi')))->toThrow(ProviderTransientException::class);
    }

    Http::fake(['*' => fn () => throw new ConnectionException('timeout')]);
    expect(fn () => $driver->chat($endpoint, new AiPrompt('hi')))->toThrow(ProviderTransientException::class);

    foreach ([401 => 'provider_auth_failed', 403 => 'provider_auth_failed', 404 => 'model_not_found', 400 => 'provider_error'] as $status => $code) {
        Http::fake(['*' => Http::response(['error' => 'x'], $status)]);

        try {
            $driver->chat($endpoint, new AiPrompt('hi'));
            $thrown = null;
        } catch (ProviderFailedException $exception) {
            $thrown = $exception->errorCode();
        }

        expect($thrown)->toBe($code);
    }
});

test('the body of an upstream error never reaches the exception', function (): void {
    Http::fake(['*' => Http::response(['error' => 'invalid key sk-live-LEAK'], 401)]);

    try {
        (new OpenAiDriver)->chat(driverEndpoint(AiProvider::OpenAi, 'gpt-4o'), new AiPrompt('hi'));
    } catch (ProviderFailedException $exception) {
        expect($exception->getMessage().json_encode($exception->context()))->not->toContain('sk-live-LEAK')->and($exception->getMessage().json_encode($exception->context()))->not->toContain('test-key-9999');
    }
});

test('a malformed answer is a final provider error', function (): void {
    Http::fake(['*' => Http::response(['unexpected' => true])]);

    expect(fn () => (new OpenAiDriver)->chat(driverEndpoint(AiProvider::OpenAi, 'gpt-4o'), new AiPrompt('hi')))->toThrow(ProviderFailedException::class)
        ->and(fn () => (new LocalOllamaDriver)->chat(driverEndpoint(AiProvider::LocalOllama, 'm', 'http://gpu01:11434', null), new AiPrompt('hi')))->toThrow(ProviderFailedException::class);
});
