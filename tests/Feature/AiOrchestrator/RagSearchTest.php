<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Http\Client\Request;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Http;
use Illuminate\Testing\TestResponse;
use Modules\AiOrchestrator\Domain\Contracts\IUnifiedAiOrchestrator;
use Modules\AiOrchestrator\Domain\Exceptions\AiOrchestratorException;
use Modules\AiOrchestrator\Domain\ValueObjects\RagAccess;
use Modules\AiOrchestrator\Infrastructure\Services\RagVectorStore;
use Modules\AiOrchestrator\Models\RagVectorDocumentChunk;

require_once __DIR__.'/AiOrchestratorSupport.php';

uses(RefreshDatabase::class);

/**
 * Multi-tenant RAG (Mod 119): the tenant and the required permission are conditions of the SQL query, evaluated before the ranking.
 * The embeddings come from a faked local Ollama: the topic of a text picks one axis of a small vector, so the ranking is predictable.
 */
function ragFakeEmbeddings(): void
{
    Http::fake(['gpu01:11434/api/embeddings' => function (Request $request) {
        $text = strtolower((string) $request['prompt']);
        $vector = [0.0, 0.0, 0.0, 0.0];

        foreach (['invoice' => 0, 'payroll' => 1, 'ledger' => 2, 'warehouse' => 3] as $topic => $axis) {
            if (str_contains($text, $topic)) {
                $vector[$axis] = 1.0;
            }
        }

        return Http::response(['embedding' => $vector === [0.0, 0.0, 0.0, 0.0] ? [0.1, 0.1, 0.1, 0.1] : $vector]);
    }]);
}

/**
 * @param  array<string, mixed>  $overrides
 */
function ragUpsert(object $test, string $type, string $id, string $text, ?string $permission = null, array $overrides = []): TestResponse
{
    return $test->postJson(AIO_API.'/rag/embeddings/upsert', array_merge([
        'source_entity_type' => $type, 'source_entity_id' => $id, 'text' => $text, 'required_rbac_permission' => $permission,
    ], $overrides));
}

function ragSetUp(object $test): void
{
    aioSetUp($test);
    aioConfigure($test, 'TextEmbeddingsRag', aioLocalPayload(['model_identifier' => 'nomic-embed-text']));
    ragFakeEmbeddings();
}

/**
 * @return list<string>
 */
function ragIds(TestResponse $response): array
{
    return array_values(array_unique(array_map('strval', $response->json('data.*.source_entity_id') ?? [])));
}

test('a record is chunked, embedded through the local model and stored zero padded to the index dimension', function (): void {
    ragSetUp($this);

    $response = ragUpsert($this, 'Invoice', 'inv-1', "Invoice for the warehouse rent.\n\nSecond paragraph about the invoice total.")->assertOk();

    expect($response->json('data.chunks'))->toBe(1)->and($response->json('data.provider'))->toBe('LocalOllama')->and($response->json('data.model'))->toBe('nomic-embed-text');

    $stored = DB::table('rag_vector_document_chunks')->first();
    $vector = json_decode((string) $stored->embedding_vector, true);

    expect($stored->tenant_id)->toBe($this->tenant->id)->and($stored->source_entity_type)->toBe('Invoice')->and($stored->chunk_index)->toBe(0)
        ->and(count($vector))->toBe(1536)->and($vector[0])->toBe(1.0)->and($vector[3])->toBe(1.0)->and($vector[4])->toBe(0.0);
});

test('re-indexing a record replaces its chunks and an empty text removes them', function (): void {
    ragSetUp($this);
    ragUpsert($this, 'Invoice', 'inv-1', str_repeat('invoice paragraph. ', 20)."\n\n".str_repeat('invoice again. ', 100))->assertOk();
    $before = RagVectorDocumentChunk::query()->where('source_entity_id', 'inv-1')->count();

    ragUpsert($this, 'Invoice', 'inv-1', 'A short replacement invoice.')->assertOk()->assertJsonPath('data.chunks', 1);

    expect($before)->toBeGreaterThanOrEqual(1)->and(RagVectorDocumentChunk::query()->where('source_entity_id', 'inv-1')->count())->toBe(1);

    ragUpsert($this, 'Invoice', 'inv-1', '')->assertOk()->assertJsonPath('data.chunks', 0);
    expect(RagVectorDocumentChunk::query()->where('source_entity_id', 'inv-1')->count())->toBe(0);
});

test('the search ranks by similarity', function (): void {
    ragSetUp($this);
    ragUpsert($this, 'Invoice', 'inv-1', 'Invoice 2027/001 for the customer')->assertOk();
    ragUpsert($this, 'KnowledgeArticle', 'kb-1', 'How the payroll closes every month')->assertOk();
    ragUpsert($this, 'Product', 'prd-1', 'Warehouse shelf for pallets')->assertOk();

    $hits = $this->postJson(AIO_API.'/rag/search', ['query' => 'Which invoice is open?', 'limit' => 3])->assertOk();

    expect($hits->json('data.0.source_entity_id'))->toBe('inv-1')->and($hits->json('data.0.score'))->toBeGreaterThan(0.99)
        ->and($hits->json('data.0.chunk_text'))->toBe('Invoice 2027/001 for the customer')->and($hits->json('data'))->toHaveCount(3)
        ->and($hits->json('data.1.score'))->toBeLessThan($hits->json('data.0.score'));

    $typed = $this->postJson(AIO_API.'/rag/search', ['query' => 'payroll', 'entity_types' => ['KnowledgeArticle']])->assertOk();
    expect(ragIds($typed))->toBe(['kb-1']);
});

test('a company never sees the vectors of another company', function (): void {
    ragSetUp($this);
    ragUpsert($this, 'Invoice', 'mine-1', 'Invoice of my company')->assertOk();

    // The other company indexes its own record with an identical topic.
    treasuryActor($this, 'owner', $this->otherTenant);
    aioConfigure($this, 'TextEmbeddingsRag', aioLocalPayload(['model_identifier' => 'nomic-embed-text']));
    ragUpsert($this, 'Invoice', 'theirs-1', 'Invoice of the other company')->assertOk();

    $theirs = $this->postJson(AIO_API.'/rag/search', ['query' => 'invoice'])->assertOk();
    expect(ragIds($theirs))->toBe(['theirs-1']);

    treasuryActAs($this, $this->actor, $this->tenant);
    $mine = $this->postJson(AIO_API.'/rag/search', ['query' => 'invoice'])->assertOk();
    expect(ragIds($mine))->toBe(['mine-1']);

    // At the store level too: the tenant is a condition of the query, whatever the caller does with the result.
    $store = app(RagVectorStore::class);
    $hits = $store->search($this->tenant->id, $store->pad([1.0, 0.0, 0.0, 0.0]), ragEverything(), null, 50);
    expect(array_column($hits, 'source_entity_id'))->toBe(['mine-1']);
});

function ragEverything(): RagAccess
{
    return RagAccess::everything();
}

test('a member only reads the chunks open to everybody and those whose permission the member holds', function (): void {
    ragSetUp($this);
    ragUpsert($this, 'Invoice', 'open-1', 'Invoice about the shared price list')->assertOk();
    ragUpsert($this, 'Invoice', 'inv-view', 'Invoice reserved to invoice readers', 'invoices.view')->assertOk();
    ragUpsert($this, 'Ledger', 'acc-read', 'Invoice posting in the ledger', 'accounting.read')->assertOk();

    $withInvoices = aioMember($this, ['ai.orchestrator.invoke', 'invoices.view']);
    treasuryActAs($this, $withInvoices);
    $hits = $this->postJson(AIO_API.'/rag/search', ['query' => 'invoice', 'limit' => 10])->assertOk();
    expect(ragIds($hits))->toEqualCanonicalizing(['open-1', 'inv-view']);

    $nobody = aioMember($this, ['ai.orchestrator.invoke']);
    treasuryActAs($this, $nobody);
    expect(ragIds($this->postJson(AIO_API.'/rag/search', ['query' => 'invoice', 'limit' => 10])->assertOk()))->toBe(['open-1']);
});

test('a module wildcard grant opens every permission of that module, and an owner reads everything', function (): void {
    ragSetUp($this);
    ragUpsert($this, 'Invoice', 'open-1', 'Invoice open to all')->assertOk();
    ragUpsert($this, 'Ledger', 'acc-1', 'Invoice entry', 'accounting.read')->assertOk();
    ragUpsert($this, 'Ledger', 'acc-2', 'Invoice reversal', 'accounting.write')->assertOk();
    ragUpsert($this, 'Payroll', 'pay-1', 'Invoice of payroll', 'payroll.view')->assertOk();

    treasuryActAs($this, aioMember($this, ['ai.orchestrator.invoke', 'accounting.*']));
    expect(ragIds($this->postJson(AIO_API.'/rag/search', ['query' => 'invoice', 'limit' => 10])->assertOk()))->toEqualCanonicalizing(['open-1', 'acc-1', 'acc-2']);

    treasuryActAs($this, $this->actor);
    expect(ragIds($this->postJson(AIO_API.'/rag/search', ['query' => 'invoice', 'limit' => 10])->assertOk()))->toEqualCanonicalizing(['open-1', 'acc-1', 'acc-2', 'pay-1']);

    treasuryActAs($this, aioMember($this, ['ai.orchestrator.invoke', '*']));
    expect(ragIds($this->postJson(AIO_API.'/rag/search', ['query' => 'invoice', 'limit' => 10])->assertOk()))->toHaveCount(4);
});

test('the permission filter is part of the SQL, not applied to a ranked list afterwards', function (): void {
    ragSetUp($this);
    // The restricted chunk is the best match of the query: if the permission filter ran after the ranking and the LIMIT, the search would
    // return nothing. It returns an open chunk instead, because the restricted one was never a candidate.
    ragUpsert($this, 'Ledger', 'secret-1', 'Invoice invoice invoice secret ledger', 'accounting.read')->assertOk();

    for ($i = 1; $i <= 3; $i++) {
        ragUpsert($this, 'Invoice', 'open-'.$i, 'Invoice number '.$i)->assertOk();
    }

    DB::enableQueryLog();
    $store = app(RagVectorStore::class);
    $hits = $store->search($this->tenant->id, $store->pad([1.0, 0.0, 1.0, 0.0]), RagAccess::granted([]), null, 1);
    $queries = collect(DB::getQueryLog())->pluck('query')->implode("\n");
    DB::disableQueryLog();

    expect(array_column($hits, 'source_entity_id'))->not->toContain('secret-1')->and($hits)->toHaveCount(1)
        ->and($queries)->toContain('tenant_id')->and($queries)->toContain('required_rbac_permission');
});

test('a vector longer than the index is refused and a shorter one is padded', function (): void {
    aioSetUp($this);
    $store = app(RagVectorStore::class);

    expect($store->pad([0.5, 0.5]))->toHaveCount(1536)
        ->and(fn () => $store->pad(array_fill(0, 1537, 0.1)))->toThrow(AiOrchestratorException::class)
        ->and(fn () => $store->pad([]))->toThrow(AiOrchestratorException::class);
});

test('the indexing request is validated, and a member cannot index', function (): void {
    ragSetUp($this);

    ragUpsert($this, 'bad type!', 'x', 'text')->assertStatus(422)->assertJsonPath('code', 'rag_entity_invalid');
    ragUpsert($this, 'Invoice', 'x', 'text', 'not a permission')->assertStatus(422)->assertJsonPath('code', 'rag_permission_invalid');
    $this->postJson(AIO_API.'/rag/embeddings/upsert', ['source_entity_type' => 'Invoice'])->assertStatus(422)->assertJsonValidationErrors(['source_entity_id', 'text']);

    treasuryActAs($this, aioMember($this, ['ai.orchestrator.invoke']));
    ragUpsert($this, 'Invoice', 'x', 'text')->assertForbidden();
});

test('the search needs a question and a configured embedding policy', function (): void {
    aioSetUp($this);

    $this->postJson(AIO_API.'/rag/search', ['query' => 'invoice'])->assertNotFound()->assertJsonPath('code', 'routing_policy_missing');
    $this->postJson(AIO_API.'/rag/search', [])->assertStatus(422)->assertJsonValidationErrors(['query']);
});

test('the embeddings of the contract serve other modules and report their cost and tokens', function (): void {
    ragSetUp($this);

    $result = app(IUnifiedAiOrchestrator::class)->generateEmbeddings($this->tenant->id, null, ['invoice one', 'payroll two']);

    expect($result->embeddings)->toHaveCount(2)->and($result->embeddings[0])->toBe([1.0, 0.0, 0.0, 0.0])->and($result->provider->value)->toBe('LocalOllama')
        ->and($result->cost)->toBe('0.000000');
});
