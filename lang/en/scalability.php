<?php

declare(strict_types=1);

return [
    'errors' => [
        'title' => 'Request refused',
        'rate_limited' => 'Too many requests for your plan. Try again in :seconds seconds.',
        'concurrent_limit' => 'Your organization already runs :limit heavy tasks at once. The task waits for a free slot.',
        'queue_full' => 'Too many tasks are waiting (limit :limit). Wait for some to finish.',
        'payload_too_large' => 'The request is larger than :kb KB allowed by your plan.',
        'batch_too_large' => 'The batch has more than :rows rows allowed by your plan.',
        'export_too_large' => 'The export has more than :rows rows allowed by your plan. Narrow the filters.',
        'stream_too_large' => 'The dataset is too large to stream directly (over :rows rows). Use the background export.',
        'unknown_resource' => 'Unknown dataset :resource.',
        'unknown_format' => 'Unsupported format :format.',
        'unknown_task_type' => 'Unknown task type :type.',
        'task_not_ready' => 'The result of the task is not available yet.',
        'artifact_gone' => 'The file is no longer available.',
        'duplicate_in_file' => 'Duplicate in the file: :key.',
    ],
    'messages' => [
        'tasks_loaded' => 'Tasks retrieved successfully.',
        'task_loaded' => 'Task retrieved successfully.',
        'task_cancel_requested' => 'The task will be stopped.',
        'task_accepted' => 'The task was accepted and runs in the background.',
        'sources_loaded' => 'Datasets retrieved successfully.',
        'data_loaded' => 'Data retrieved successfully.',
        'limits_loaded' => 'Limits retrieved successfully.',
        'kpis_loaded' => 'Figures retrieved successfully.',
    ],
    'titles' => [
        'export' => 'Export of :resource',
        'import' => 'Import of :resource',
    ],
];
