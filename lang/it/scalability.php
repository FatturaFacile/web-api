<?php

declare(strict_types=1);

return [
    'errors' => [
        'title' => 'Richiesta rifiutata',
        'rate_limited' => 'Troppe richieste per il tuo piano. Riprova tra :seconds secondi.',
        'concurrent_limit' => 'La tua organizzazione sta già eseguendo :limit attività pesanti in parallelo. L\'attività attende uno slot libero.',
        'queue_full' => 'Troppe attività in attesa (limite :limit). Attendi che alcune terminino.',
        'payload_too_large' => 'La richiesta supera i :kb KB consentiti dal tuo piano.',
        'batch_too_large' => 'Il lotto supera le :rows righe consentite dal tuo piano.',
        'export_too_large' => 'L\'esportazione supera le :rows righe consentite dal tuo piano. Restringi i filtri.',
        'stream_too_large' => 'L\'insieme di dati è troppo grande per il download diretto (oltre :rows righe). Usa l\'esportazione in background.',
        'unknown_resource' => 'Insieme di dati :resource sconosciuto.',
        'unknown_format' => 'Formato :format non supportato.',
        'unknown_task_type' => 'Tipo di attività :type sconosciuto.',
        'task_not_ready' => 'Il risultato dell\'attività non è ancora disponibile.',
        'artifact_gone' => 'Il file non è più disponibile.',
        'duplicate_in_file' => 'Duplicato nel file: :key.',
    ],
    'messages' => [
        'tasks_loaded' => 'Attività recuperate correttamente.',
        'task_loaded' => 'Attività recuperata correttamente.',
        'task_cancel_requested' => 'L\'attività verrà interrotta.',
        'task_accepted' => 'L\'attività è stata accettata ed è in esecuzione in background.',
        'sources_loaded' => 'Insiemi di dati recuperati correttamente.',
        'data_loaded' => 'Dati recuperati correttamente.',
        'limits_loaded' => 'Limiti recuperati correttamente.',
        'kpis_loaded' => 'Indicatori recuperati correttamente.',
    ],
    'titles' => [
        'export' => 'Esportazione di :resource',
        'import' => 'Importazione di :resource',
    ],
];
