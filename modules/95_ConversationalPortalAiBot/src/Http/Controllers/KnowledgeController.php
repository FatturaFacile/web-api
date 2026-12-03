<?php

declare(strict_types=1);

namespace Modules\ConversationalPortalAiBot\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Gate;
use Modules\ConversationalPortalAiBot\Application\Services\KnowledgeService;
use Modules\ConversationalPortalAiBot\Http\Controllers\Concerns\InteractsWithChatbot;
use Modules\ConversationalPortalAiBot\Http\Requests\SaveDocumentRequest;
use Modules\ConversationalPortalAiBot\Models\ChatbotKnowledgeChunk;
use OpenApi\Attributes as OA;

/**
 * Management of the multilingual knowledge base the bot answers from: documents (manuals, warranty terms, FAQs), indexing status and re-indexing.
 */
final class KnowledgeController extends Controller
{
    use ApiResponse;
    use InteractsWithChatbot;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/portal-chatbot/knowledge/documents', operationId: 'chatbotKnowledgeIndex', summary: 'Knowledge documents (filter by locale and source type)', security: self::SECURITY, tags: ['Portal chatbot'], responses: [new OA\Response(response: 200, description: 'Documents')])]
    public function index(Request $request, KnowledgeService $service): JsonResponse
    {
        Gate::authorize('viewAny', ChatbotKnowledgeChunk::class);

        return $this->successResponse($service->documents($request->query('locale') ? (string) $request->query('locale') : null, $request->query('source_type') ? (string) $request->query('source_type') : null), $this->message('listed'));
    }

    #[OA\Get(path: '/api/v1/portal-chatbot/knowledge/status', operationId: 'chatbotKnowledgeStatus', summary: 'Indexing status of the knowledge base', security: self::SECURITY, tags: ['Portal chatbot'], responses: [new OA\Response(response: 200, description: 'Status')])]
    public function status(KnowledgeService $service): JsonResponse
    {
        Gate::authorize('viewAny', ChatbotKnowledgeChunk::class);

        return $this->successResponse($service->status(), $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/portal-chatbot/knowledge/documents', operationId: 'chatbotKnowledgeStore', summary: 'Add or replace a knowledge document in one language', security: self::SECURITY, tags: ['Portal chatbot'], responses: [new OA\Response(response: 201, description: 'Document indexed')])]
    public function store(SaveDocumentRequest $request, KnowledgeService $service): JsonResponse
    {
        Gate::authorize('create', ChatbotKnowledgeChunk::class);

        return $this->createdResponse($service->upsertDocument($request->validated()), $this->message('document_saved'));
    }

    #[OA\Delete(path: '/api/v1/portal-chatbot/knowledge/documents/{sourceType}/{sourceId}', operationId: 'chatbotKnowledgeDestroy', summary: 'Remove a knowledge document (optionally one language)', security: self::SECURITY, tags: ['Portal chatbot'], responses: [new OA\Response(response: 200, description: 'Removed')])]
    public function destroy(Request $request, string $sourceType, string $sourceId, KnowledgeService $service): JsonResponse
    {
        Gate::authorize('create', ChatbotKnowledgeChunk::class);

        return $this->successResponse(['removed' => $service->deleteDocument($sourceType, $sourceId, $request->query('locale') ? (string) $request->query('locale') : null)], $this->message('document_deleted'));
    }

    #[OA\Post(path: '/api/v1/portal-chatbot/knowledge/reindex', operationId: 'chatbotKnowledgeReindex', summary: 'Rebuild the search index and the embeddings of the knowledge base', security: self::SECURITY, tags: ['Portal chatbot'], responses: [new OA\Response(response: 200, description: 'Index rebuilt')])]
    public function reindex(Request $request, KnowledgeService $service): JsonResponse
    {
        Gate::authorize('create', ChatbotKnowledgeChunk::class);

        return $this->successResponse($service->reindex($request->query('source_id') ? (string) $request->query('source_id') : null), $this->message('reindexed'));
    }
}
