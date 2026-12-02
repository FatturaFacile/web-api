<?php

declare(strict_types=1);

namespace Modules\Wms\Scanning\Support;

/**
 * The result of verifying or posting one scan of a guided flow: the feedback directive and the data the screen needs next.
 */
final readonly class ScanOutcome
{
    /**
     * @param  array<string, mixed>  $data
     */
    public function __construct(public ScanFeedback $feedback, public array $data = []) {}

    /**
     * @return array<string, mixed>
     */
    public function toArray(): array
    {
        return ['accepted' => ! $this->feedback->isError(), 'feedback' => $this->feedback->toArray(), 'data' => $this->data === [] ? (object) [] : $this->data];
    }
}
