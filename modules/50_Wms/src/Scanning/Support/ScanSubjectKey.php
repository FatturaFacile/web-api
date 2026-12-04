<?php

declare(strict_types=1);

namespace Modules\Wms\Scanning\Support;

use Modules\Wms\Scanning\Enums\ScanWorkflow;

/**
 * Names what an event writes to ("the pick line X", "the count of bin B in session S", "the transfer order T"), so two events
 * of different terminals aimed at the same thing can be told apart from unrelated ones. Pure: reads the payload only.
 */
final class ScanSubjectKey
{
    private const int MAX_LENGTH = 160;

    /**
     * @param  array<string, mixed>  $payload
     */
    public static function for(ScanWorkflow $workflow, array $payload): ?string
    {
        $part = match (true) {
            ! empty($payload['pick_line_id']) => 'line:'.$payload['pick_line_id'],
            ! empty($payload['transfer_order_id']) => 'transfer:'.$payload['transfer_order_id'],
            ! empty($payload['purchase_order_id']) => 'order:'.$payload['purchase_order_id'],
            ! empty($payload['load_unit_id']) => 'unit:'.$payload['load_unit_id'],
            ! empty($payload['session_id']) => 'session:'.$payload['session_id'].(empty($payload['bin_code']) ? '' : '@'.$payload['bin_code']),
            ! empty($payload['stock_item_id']) => 'item:'.$payload['stock_item_id'].(empty($payload['source_bin_code']) ? '' : '@'.$payload['source_bin_code']),
            default => null,
        };

        if ($part === null) {
            return null;
        }

        $key = $workflow->value.'|'.$part;

        return strlen($key) > self::MAX_LENGTH ? $workflow->value.'|h:'.sha1($part) : $key;
    }
}
