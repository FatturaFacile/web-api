<?php

declare(strict_types=1);

namespace Modules\DangerousGoods\Application\Services;

use App\Contracts\DeliveryNoteAnnexProvider;
use Modules\Invoicing\Models\SalesDeliveryNote;

/**
 * The ADR block of the printed delivery note: the official description of every dangerous goods line, the summary by transport category with the points
 * and the restrictive tunnel code, and the statements of the 1,000 point exemption and of the limited quantities.
 */
final class DeliveryNoteAdrAnnex implements DeliveryNoteAnnexProvider
{
    public function __construct(private readonly AdrComplianceService $compliance, private readonly AdrDictionary $dictionary) {}

    /**
     * @return array<string, mixed>|null
     */
    public function annexFor(string $deliveryNoteId, ?string $language): ?array
    {
        $note = SalesDeliveryNote::query()->find($deliveryNoteId);

        if ($note === null) {
            return null;
        }

        $evaluation = $this->compliance->forDeliveryNote($note, $language, false);

        if ($evaluation['has_dangerous_goods'] !== true) {
            return null;
        }

        return [
            'evaluation' => $evaluation,
            'text' => $this->dictionary->phrases((string) $evaluation['language'], 'ADR.PRINT.'),
        ];
    }
}
