<?php

declare(strict_types=1);

namespace Modules\PosTerminal\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use App\Models\PosSession;
use App\Models\PosTerminal;
use Illuminate\Http\JsonResponse;
use Modules\PosTerminal\Domain\Enums\SessionStatus;
use Modules\PosTerminal\Domain\Exceptions\PosException;
use Modules\PosTerminal\Http\Controllers\Concerns\InteractsWithPos;
use Modules\PosTerminal\Http\Requests\SavePosTerminalRequest;
use Modules\PosTerminal\Http\Resources\PosTerminalResource;
use OpenApi\Attributes as OA;

/**
 * Terminal management: warehouse, price list, jurisdiction, offline mode and the settings document (shortcuts, receipt layout, rounding).
 */
final class PosTerminalController extends Controller
{
    use ApiResponse;
    use InteractsWithPos;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/pos-terminal/terminals', operationId: 'posTerminalTerminalsIndex', summary: 'List the POS terminals', security: self::SECURITY, tags: ['POS Terminal'], responses: [new OA\Response(response: 200, description: 'Terminals')])]
    public function index(): JsonResponse
    {
        $query = PosTerminal::query()->orderBy('terminal_code');

        if (request()->boolean('active')) {
            $query->where('is_active', true);
        }

        return $this->successResponse(PosTerminalResource::collection($query->get()), $this->message('listed'));
    }

    #[OA\Get(path: '/api/v1/pos-terminal/terminals/{id}', operationId: 'posTerminalTerminalsShow', summary: 'Show a POS terminal', security: self::SECURITY, tags: ['POS Terminal'], responses: [new OA\Response(response: 200, description: 'Terminal')])]
    public function show(string $id): JsonResponse
    {
        return $this->successResponse(new PosTerminalResource($this->find($id)), $this->message('listed'));
    }

    #[OA\Post(path: '/api/v1/pos-terminal/terminals', operationId: 'posTerminalTerminalsStore', summary: 'Create a POS terminal', security: self::SECURITY, tags: ['POS Terminal'], responses: [new OA\Response(response: 201, description: 'Terminal')])]
    public function store(SavePosTerminalRequest $request): JsonResponse
    {
        $terminal = PosTerminal::create($this->attributes($request->validated()) + ['is_active' => true]);

        return $this->createdResponse(new PosTerminalResource($terminal), $this->message('terminal_saved'));
    }

    #[OA\Put(path: '/api/v1/pos-terminal/terminals/{id}', operationId: 'posTerminalTerminalsUpdate', summary: 'Update a POS terminal', security: self::SECURITY, tags: ['POS Terminal'], responses: [new OA\Response(response: 200, description: 'Terminal')])]
    public function update(SavePosTerminalRequest $request, string $id): JsonResponse
    {
        $terminal = $this->find($id);
        $terminal->update($this->attributes($request->validated()));

        return $this->successResponse(new PosTerminalResource($terminal->refresh()), $this->message('terminal_saved'));
    }

    #[OA\Delete(path: '/api/v1/pos-terminal/terminals/{id}', operationId: 'posTerminalTerminalsDestroy', summary: 'Delete a POS terminal without an open session', security: self::SECURITY, tags: ['POS Terminal'], responses: [new OA\Response(response: 200, description: 'Deleted')])]
    public function destroy(string $id): JsonResponse
    {
        $terminal = $this->find($id);
        $holding = PosSession::query()->where('pos_terminal_id', $terminal->id)->whereIn('status', [SessionStatus::OPEN->value, SessionStatus::CLOSING_CONTROL->value])->exists();

        if ($holding) {
            throw PosException::because('terminal_has_open_session');
        }

        $terminal->delete();

        return $this->successResponse(null, $this->message('terminal_deleted'));
    }

    private function find(string $id): PosTerminal
    {
        return PosTerminal::query()->findOrFail($id);
    }

    /**
     * @param  array<string, mixed>  $validated
     * @return array<string, mixed>
     */
    private function attributes(array $validated): array
    {
        // The API names (default_price_list_id, allow_offline_mode) map to the columns of the till configuration.
        foreach (['default_price_list_id' => 'price_list_id', 'allow_offline_mode' => 'offline_enabled'] as $api => $column) {
            if (array_key_exists($api, $validated)) {
                $validated[$column] = $validated[$api];
                unset($validated[$api]);
            }
        }

        if (array_key_exists('settings', $validated)) {
            $validated['settings_json'] = $validated['settings'];
            unset($validated['settings']);
        }

        return $validated;
    }
}
