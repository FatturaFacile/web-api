<?php

declare(strict_types=1);

namespace Modules\OmnichannelMessaging\Application\Queries;

use Illuminate\Pagination\LengthAwarePaginator;
use Modules\OmnichannelMessaging\Models\ConversationThread;
use Modules\OmnichannelMessaging\Models\MessageDeliveryLog;

/**
 * The timeline of one thread, oldest message first.
 */
final class GetConversationThreadMessagesQuery
{
    /**
     * @return LengthAwarePaginator<int, MessageDeliveryLog>
     */
    public function handle(ConversationThread $thread, int $perPage = 100): LengthAwarePaginator
    {
        return MessageDeliveryLog::query()
            ->where('thread_id', $thread->id)
            ->orderBy('created_at')
            ->orderBy('id')
            ->paginate(max(1, min(100, $perPage)));
    }

    /**
     * The latest messages of a thread, oldest first, for the drawer of a record.
     *
     * @return list<MessageDeliveryLog>
     */
    public function latest(ConversationThread $thread, int $limit = 100): array
    {
        return MessageDeliveryLog::query()
            ->where('thread_id', $thread->id)
            ->orderByDesc('created_at')
            ->orderByDesc('id')
            ->limit(max(1, min(200, $limit)))
            ->get()
            ->reverse()
            ->values()
            ->all();
    }
}
