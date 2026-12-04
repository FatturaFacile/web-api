<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Infrastructure\Copilot;

use App\Models\User;
use Illuminate\Support\Facades\Auth;
use Modules\CollaborationWorkspace\Application\Contracts\CopilotGateway;
use Modules\CollaborationWorkspace\Application\Dto\CopilotAnswer;
use Modules\Copilot\Commands\SendCopilotPromptCommand;
use Modules\Copilot\DTOs\PromptContext;
use Throwable;

/**
 * Asks the ERP Copilot (Mod 095) as the mapped user: the user is the acting user of the whole turn, so the permissions, the tool access and the tenant
 * boundary of the Copilot apply exactly as in the web app. A turn the Copilot refuses (disabled, quota, no provider) is reported as a failed answer.
 */
final class ModuleCopilotGateway implements CopilotGateway
{
    public function __construct(private readonly SendCopilotPromptCommand $copilot) {}

    public function ask(User $user, string $tenantId, string $prompt, string $locale): CopilotAnswer
    {
        $previous = Auth::user();
        Auth::setUser($user);

        try {
            $message = $this->copilot->execute($user, $tenantId, $prompt, $locale, new PromptContext(route: 'collaboration-chat'));
            $citations = [];

            foreach ((array) $message->citations_json as $citation) {
                if (! is_array($citation)) {
                    continue;
                }

                $label = $citation['title'] ?? $citation['label'] ?? $citation['name'] ?? null;
                $url = $citation['url'] ?? null;

                if (is_string($label) && $label !== '') {
                    $citations[] = ['label' => $label, 'url' => is_string($url) && str_starts_with($url, 'http') ? $url : null];
                }
            }

            return new CopilotAnswer(true, (string) $message->content_markdown, array_slice($citations, 0, 5));
        } catch (Throwable $exception) {
            report($exception);

            return new CopilotAnswer(false, '');
        } finally {
            if ($previous !== null) {
                Auth::setUser($previous);
            }
        }
    }
}
