<?php

declare(strict_types=1);

namespace Modules\ConversationalPortalAiBot\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\ConversationalPortalAiBot\Application\Services\BotToolRegistry;
use Modules\ConversationalPortalAiBot\Application\Services\ChannelConfigService;
use Modules\ConversationalPortalAiBot\Domain\Enums\ChannelType;
use Modules\ConversationalPortalAiBot\Domain\Enums\PartyRole;
use Modules\ConversationalPortalAiBot\Domain\Services\ChatLocales;
use Modules\ConversationalPortalAiBot\Http\Controllers\Concerns\InteractsWithChatbot;
use Modules\ConversationalPortalAiBot\Http\Requests\SaveChannelConfigRequest;
use Modules\ConversationalPortalAiBot\Http\Resources\ChannelConfigResource;
use Modules\ConversationalPortalAiBot\Models\ChatbotChannelConfig;
use OpenApi\Attributes as OA;

/**
 * Configuration of the chat channels of the company (portal, public web widget, WhatsApp Business bridge, Telegram).
 */
final class ChannelConfigController extends Controller
{
    use ApiResponse;
    use InteractsWithChatbot;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/portal-chatbot/channels', operationId: 'chatbotChannelsIndex', summary: 'Chat channel configurations of the company', security: self::SECURITY, tags: ['Portal chatbot'], responses: [new OA\Response(response: 200, description: 'Channels')])]
    public function index(ChannelConfigService $service): JsonResponse
    {
        Gate::authorize('viewAny', ChatbotChannelConfig::class);

        return $this->successResponse(ChannelConfigResource::collection($service->list()), $this->message('listed'));
    }

    #[OA\Get(path: '/api/v1/portal-chatbot/options', operationId: 'chatbotOptions', summary: 'Locales, channels, roles and tools the configuration can use', security: self::SECURITY, tags: ['Portal chatbot'], responses: [new OA\Response(response: 200, description: 'Options')])]
    public function options(BotToolRegistry $tools): JsonResponse
    {
        Gate::authorize('viewAny', ChatbotChannelConfig::class);

        return $this->successResponse([
            'locales' => ChatLocales::SUPPORTED,
            'channels' => array_map(static fn (ChannelType $channel): string => $channel->value, ChannelType::cases()),
            'roles' => array_map(static fn (PartyRole $role): string => $role->value, PartyRole::cases()),
            'tools' => $tools->names(),
            'tool_matrix' => config('portal_chatbot.tool_matrix'),
        ], $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/portal-chatbot/channels', operationId: 'chatbotChannelsStore', summary: 'Add a chat channel', security: self::SECURITY, tags: ['Portal chatbot'], responses: [new OA\Response(response: 201, description: 'Channel')])]
    public function store(SaveChannelConfigRequest $request, ChannelConfigService $service): JsonResponse
    {
        Gate::authorize('create', ChatbotChannelConfig::class);

        return $this->createdResponse(new ChannelConfigResource($service->create($request->validated())), $this->message('channel_saved'));
    }

    #[OA\Get(path: '/api/v1/portal-chatbot/channels/{id}', operationId: 'chatbotChannelsShow', summary: 'One chat channel', security: self::SECURITY, tags: ['Portal chatbot'], responses: [new OA\Response(response: 200, description: 'Channel')])]
    public function show(string $id, ChannelConfigService $service): JsonResponse
    {
        $config = $service->find($id);
        Gate::authorize('view', $config);

        return $this->successResponse(new ChannelConfigResource($config), $this->message('loaded'));
    }

    #[OA\Put(path: '/api/v1/portal-chatbot/channels/{id}', operationId: 'chatbotChannelsUpdate', summary: 'Change a chat channel', security: self::SECURITY, tags: ['Portal chatbot'], responses: [new OA\Response(response: 200, description: 'Channel')])]
    public function update(SaveChannelConfigRequest $request, string $id, ChannelConfigService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new ChannelConfigResource($service->update($id, $request->validated())), $this->message('channel_saved'));
    }

    #[OA\Post(path: '/api/v1/portal-chatbot/channels/{id}/rotate-key', operationId: 'chatbotChannelsRotateKey', summary: 'Issue a new public key (the old widget snippet and webhook URL stop working)', security: self::SECURITY, tags: ['Portal chatbot'], responses: [new OA\Response(response: 200, description: 'Channel')])]
    public function rotateKey(string $id, ChannelConfigService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new ChannelConfigResource($service->rotateKey($id)), $this->message('channel_saved'));
    }

    #[OA\Delete(path: '/api/v1/portal-chatbot/channels/{id}', operationId: 'chatbotChannelsDestroy', summary: 'Remove a chat channel', security: self::SECURITY, tags: ['Portal chatbot'], responses: [new OA\Response(response: 200, description: 'Removed')])]
    public function destroy(string $id, ChannelConfigService $service): JsonResponse
    {
        Gate::authorize('delete', $service->find($id));
        $service->delete($id);

        return $this->successResponse(null, $this->message('channel_deleted'));
    }
}
