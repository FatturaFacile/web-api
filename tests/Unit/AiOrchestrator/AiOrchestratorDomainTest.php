<?php

declare(strict_types=1);

use Modules\AiOrchestrator\Application\Services\EndpointUrlGuard;
use Modules\AiOrchestrator\Domain\Enums\AiProvider;
use Modules\AiOrchestrator\Domain\Enums\BudgetCurrency;
use Modules\AiOrchestrator\Domain\Enums\DataResidencyMode;
use Modules\AiOrchestrator\Domain\Enums\TaskCapability;
use Modules\AiOrchestrator\Domain\Exceptions\AiOrchestratorException;
use Modules\AiOrchestrator\Domain\Services\CostEstimator;
use Modules\AiOrchestrator\Domain\Services\TextChunker;
use Modules\AiOrchestrator\Domain\ValueObjects\ProviderEndpoint;
use Modules\AiOrchestrator\Domain\ValueObjects\RagAccess;

test('only Ollama and vLLM are local, and every other provider needs a key', function (): void {
    foreach ([AiProvider::LocalOllama, AiProvider::LocalVllm] as $local) {
        expect($local->isLocal())->toBeTrue()->and($local->requiresApiKey())->toBeFalse();
    }

    foreach ([AiProvider::GoogleGemini, AiProvider::OpenAi, AiProvider::GitHubCopilotModels, AiProvider::AnthropicClaude] as $cloud) {
        expect($cloud->isCloud())->toBeTrue()->and($cloud->requiresApiKey())->toBeTrue();
    }

    expect(AiProvider::AnthropicClaude->supportsEmbeddings())->toBeFalse()->and(AiProvider::OpenAi->supportsEmbeddings())->toBeTrue();
});

test('the strict residency mode allows local servers only', function (): void {
    $strict = DataResidencyMode::StrictLocalOnPremiseOnly;

    expect($strict->allows(AiProvider::LocalOllama, null))->toBeTrue()
        ->and($strict->allows(AiProvider::LocalVllm, 'http://gpu01:8000'))->toBeTrue()
        ->and($strict->allows(AiProvider::OpenAi, 'https://eu.api.openai.com/v1'))->toBeFalse()
        ->and($strict->allows(AiProvider::GoogleGemini, null))->toBeFalse();
});

test('the regional residency mode allows a cloud provider only with an explicit endpoint', function (): void {
    $regional = DataResidencyMode::EuChRegionOnly;

    expect($regional->allows(AiProvider::OpenAi, null))->toBeFalse()
        ->and($regional->allows(AiProvider::OpenAi, '   '))->toBeFalse()
        ->and($regional->allows(AiProvider::OpenAi, 'https://eu.api.openai.com/v1'))->toBeTrue()
        ->and($regional->allows(AiProvider::LocalOllama, null))->toBeTrue()
        ->and(DataResidencyMode::CloudAllowed->allows(AiProvider::AnthropicClaude, null))->toBeTrue();
});

test('every enum lists its values', function (): void {
    expect(TaskCapability::values())->toBe(['ChatCopilot', 'DocumentVisionOcr', 'TextEmbeddingsRag', 'CodeAndFormulaGeneration', 'AnomalyClassification'])
        ->and(AiProvider::values())->toBe(['GoogleGemini', 'OpenAi', 'GitHubCopilotModels', 'AnthropicClaude', 'LocalOllama', 'LocalVllm'])
        ->and(DataResidencyMode::values())->toBe(['CloudAllowed', 'EuChRegionOnly', 'StrictLocalOnPremiseOnly'])
        ->and(BudgetCurrency::values())->toBe(['CHF', 'EUR', 'USD']);
});

test('the cost comes from the price table of the model, in the budget currency', function (): void {
    $costs = new CostEstimator(
        ['OpenAi' => ['gpt-4o-mini' => ['input' => 0.15, 'output' => 0.60], 'gpt-4o' => ['input' => 2.5, 'output' => 10.0], '*' => ['input' => 2.5, 'output' => 10.0]], 'LocalOllama' => ['*' => ['input' => 0.0, 'output' => 0.0]]],
        ['USD' => 1.0, 'CHF' => 0.8, 'EUR' => 0.9],
    );

    // 1M input + 1M output of gpt-4o = 2.5 + 10 USD; the mini model is matched first by its longer prefix.
    expect($costs->estimate(AiProvider::OpenAi, 'gpt-4o', 1_000_000, 1_000_000, BudgetCurrency::USD))->toBe('12.500000')
        ->and($costs->estimate(AiProvider::OpenAi, 'gpt-4o', 1_000_000, 1_000_000, BudgetCurrency::CHF))->toBe('10.000000')
        ->and($costs->estimate(AiProvider::OpenAi, 'gpt-4o-mini', 1_000_000, 1_000_000, BudgetCurrency::USD))->toBe('0.750000')
        ->and($costs->estimate(AiProvider::OpenAi, 'unknown-model', 1_000_000, 0, BudgetCurrency::USD))->toBe('2.500000')
        ->and($costs->estimate(AiProvider::LocalOllama, 'llama3.3:70b', 9_000_000, 9_000_000, BudgetCurrency::CHF))->toBe('0.000000');
});

test('amounts convert between budget currencies through the USD rates', function (): void {
    $costs = new CostEstimator([], ['USD' => 1.0, 'CHF' => 0.8, 'EUR' => 0.9]);

    expect($costs->convert(8.0, 'CHF', 'USD'))->toEqualWithDelta(10.0, 0.0001)
        ->and($costs->convert(10.0, 'USD', 'EUR'))->toEqualWithDelta(9.0, 0.0001)
        ->and($costs->convert(5.0, 'CHF', 'CHF'))->toBe(5.0);
});

test('the chunker keeps paragraphs together and cuts a long paragraph in overlapping windows', function (): void {
    $chunker = new TextChunker(chunkChars: 200, overlapChars: 50);

    expect($chunker->chunk(''))->toBe([])
        ->and($chunker->chunk("First paragraph.\n\nSecond paragraph."))->toBe(["First paragraph.\n\nSecond paragraph."]);

    $long = str_repeat('abcdefghij', 50);
    $chunks = $chunker->chunk($long);

    expect(count($chunks))->toBeGreaterThan(2);

    foreach ($chunks as $chunk) {
        expect(mb_strlen($chunk))->toBeLessThanOrEqual(200);
    }

    // The windows overlap: the end of a chunk starts the next one.
    expect(str_starts_with($chunks[1], mb_substr($chunks[0], -50)))->toBeTrue();
});

test('the chunker starts a new chunk when the next paragraph would not fit', function (): void {
    $chunker = new TextChunker(chunkChars: 200, overlapChars: 20);
    $first = str_repeat('a', 120);
    $second = str_repeat('b', 120);

    expect($chunker->chunk($first."\n\n".$second))->toBe([$first, $second]);
});

test('the permissions of a caller become the filter of the RAG search', function (): void {
    expect(RagAccess::granted(['*'])->unrestricted)->toBeTrue();

    $access = RagAccess::granted(['invoices.view', 'accounting.*', 'invoices.view']);

    expect($access->unrestricted)->toBeFalse()
        ->and($access->permissions)->toBe(['invoices.view'])
        ->and($access->permissionPrefixes)->toBe(['accounting.'])
        ->and(RagAccess::granted([])->permissions)->toBe([]);
});

test('an endpoint must be a safe URL', function (): void {
    $guard = new EndpointUrlGuard;

    expect(fn () => $guard->assertValid('http://gpu01.internal:11434', AiProvider::LocalOllama))->not->toThrow(AiOrchestratorException::class)
        ->and(fn () => $guard->assertValid('https://eu.api.openai.com/v1', AiProvider::OpenAi))->not->toThrow(AiOrchestratorException::class)
        ->and(fn () => $guard->assertValid(null, AiProvider::OpenAi))->not->toThrow(AiOrchestratorException::class);

    foreach ([
        ['http://eu.api.openai.com/v1', AiProvider::OpenAi],
        ['ftp://gpu01/ollama', AiProvider::LocalOllama],
        ['http://user:secret@gpu01:11434', AiProvider::LocalOllama],
        ['http://169.254.169.254/latest/meta-data', AiProvider::LocalOllama],
        ['not a url', AiProvider::LocalOllama],
    ] as [$url, $provider]) {
        expect(fn () => $guard->assertValid($url, $provider))->toThrow(AiOrchestratorException::class);
    }
});

test('a provider endpoint never shows its key in a dump', function (): void {
    $endpoint = new ProviderEndpoint(AiProvider::OpenAi, 'gpt-4o', 'https://api.openai.com/v1', 'sk-super-secret-1234');

    expect(print_r($endpoint, true))->not->toContain('sk-super-secret')
        ->and($endpoint->apiKey())->toBe('sk-super-secret-1234')
        ->and((new ProviderEndpoint(AiProvider::OpenAi, 'm', 'u', ''))->apiKey())->toBeNull();
});
