<?php

declare(strict_types=1);

return [
    'follow_up_title' => 'Seguito: :title',
    'errors' => [
        'transition_not_allowed' => 'Da :from non si può passare a :to.',
        'containment_missing' => 'Indica il tipo o l\'azione di contenimento prima di completarlo.',
        'actions_not_implemented' => 'Le azioni vanno completate prima della verifica: :numbers.',
        'verification_date_required' => 'Indica la data o il ritardo della verifica di efficacia.',
        'analysis_other_nonconformity' => 'L\'analisi indicata non appartiene a questa non conformità.',
        'root_cause_required' => 'Indica la causa radice per concludere l\'analisi.',
        'analysis_in_use' => 'L\'analisi è collegata a un\'azione CAPA e non può essere eliminata.',
        'upload_failed' => 'Il file non è stato salvato.',
        'ishikawa_category' => 'Le categorie ammesse sono: man, machine, method, material, measurement, environment.',
    ],
    'report' => [
        'number' => 'Numero', 'source' => 'Origine', 'severity' => 'Gravità', 'priority' => 'Priorità', 'status' => 'Stato',
        'detected_at' => 'Data rilevazione', 'due_date' => 'Scadenza', 'department' => 'Reparto', 'lot_number' => 'Lotto',
        'affected_quantity' => 'Quantità interessata', 'non_quality_cost' => 'Costo della non qualità',
        'containment' => 'Contenimento', 'containment_type' => 'Tipo di contenimento', 'blocked_quantity' => 'Quantità bloccata',
        'containment_action' => 'Azione immediata', 'containment_completed_at' => 'Contenimento completato', 'root_cause' => 'Causa radice',
        'analyses' => 'Analisi delle cause', 'none' => 'Nessuno', 'actions' => 'Azioni correttive e preventive', 'type' => 'Tipo',
        'title' => 'Titolo', 'due' => 'Scadenza', 'check_due' => 'Verifica entro', 'result' => 'Esito', 'evidence' => 'Evidenze', 'timeline' => 'Storico',
    ],
    'enums' => [
        'source' => ['supplier' => 'Fornitore', 'customer_complaint' => 'Reclamo cliente', 'internal' => 'Interna', 'audit' => 'Audit', 'manufacturing' => 'Produzione'],
        'severity' => ['minor' => 'Minore', 'major' => 'Maggiore', 'critical' => 'Critica'],
        'priority' => ['low' => 'Bassa', 'medium' => 'Media', 'high' => 'Alta', 'urgent' => 'Urgente'],
        'status' => ['open' => 'Aperta', 'investigating' => 'In analisi', 'containment' => 'Contenimento', 'rca_in_progress' => 'Analisi cause', 'capa_in_progress' => 'CAPA in corso', 'verification' => 'Verifica', 'closed' => 'Chiusa', 'cancelled' => 'Annullata'],
        'containment' => ['quarantine' => 'Quarantena', 'rework' => 'Rilavorazione', 'scrap' => 'Scarto', 'sort' => 'Selezione', 'return_to_vendor' => 'Reso al fornitore', 'use_as_is' => 'Utilizzo in deroga'],
        'method' => ['five_whys' => '5 Perché', 'ishikawa' => 'Ishikawa', 'eight_d' => '8D'],
        'category' => ['man' => 'Persone', 'machine' => 'Macchine', 'method' => 'Metodo', 'material' => 'Materiali', 'measurement' => 'Misura', 'environment' => 'Ambiente'],
        'capa_type' => ['corrective' => 'Correttiva', 'preventive' => 'Preventiva'],
        'capa_status' => ['open' => 'Pianificata', 'in_progress' => 'In corso', 'completed' => 'Implementata', 'verified' => 'Verificata efficace', 'ineffective' => 'Inefficace', 'cancelled' => 'Annullata'],
        'event' => ['raised' => 'Aperta', 'updated' => 'Modificata', 'status_changed' => 'Cambio di stato', 'closed' => 'Chiusa', 'containment_completed' => 'Contenimento completato', 'evidence_added' => 'Evidenza aggiunta', 'evidence_removed' => 'Evidenza rimossa', 'rca_opened' => 'Analisi aperta', 'rca_updated' => 'Analisi modificata', 'rca_concluded' => 'Analisi conclusa', 'rca_deleted' => 'Analisi eliminata', 'capa_raised' => 'CAPA emessa', 'verification_scheduled' => 'Verifica pianificata'],
    ],
];
